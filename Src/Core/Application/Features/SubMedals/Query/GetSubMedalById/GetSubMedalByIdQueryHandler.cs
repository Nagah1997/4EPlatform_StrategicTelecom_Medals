using ControlPanel.ORGHierararchy.Protos;
using DynamicWorkflow.Workflow.Application.Protos;

namespace _4EPlatform.Application.Features.SubMedals.Query.GetSubMedalById
{
    public class GetSubMedalByIdQueryHandler : IRequestHandler<GetSubMedalByIdQuery, ResponseDTO>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        public ResponseDTO _responseDTO;
        private readonly OrgProtoService.OrgProtoServiceClient _orgProtoService;
        private readonly UserProtoService.UserProtoServiceClient _userProtoServiceClient;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Guid _loggedInUserId;
        public GetSubMedalByIdQueryHandler(IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, UserProtoService.UserProtoServiceClient protoServiceClient,
             OrgProtoService.OrgProtoServiceClient orgProtoService)
        {
            _httpContextAccessor = httpContextAccessor;
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _responseDTO = new ResponseDTO();
            _userProtoServiceClient = protoServiceClient;
            _orgProtoService = orgProtoService;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        public async Task<ResponseDTO> Handle(GetSubMedalByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                GetSubMedalByIdDto? subMedalsDtos = await GetSubMedalById(request);

                if (subMedalsDtos == null) return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);


                List<string> ids = subMedalsDtos.subMedals.Select(a => a.UserOrOrgId.ToString()).ToList();

                if (subMedalsDtos.subMedals.Any(a => a.avalible_For == Avalible_for.user))
                {
                    // get info users
                    GetAllUsersByIdsResponse users = await GetUsers(ids);

                    foreach (var item in subMedalsDtos.subMedals)
                    {
                        var user = users.Users.FirstOrDefault(a => a.UserId.Equals(item.UserOrOrgId.ToString(), StringComparison.OrdinalIgnoreCase));
                        if (user != null)
                        {
                            item.UserOrOrgName = user?.FirstName + " " + user?.SecondName + " " + user?.ThirdName + " " + user?.FourthName;
                        }
                    }
                }
                else
                {
                    // get info orgs 
                    GetOrgHierarchyByIdsResponse orgs = await GetOrgs(ids);

                    foreach (var item in subMedalsDtos.subMedals)
                    {
                        var org = orgs.Orgs.FirstOrDefault(a => a.Id.Equals(item.UserOrOrgId.ToString(), StringComparison.OrdinalIgnoreCase));
                        if (org != null)
                        {
                            item.UserOrOrgName = org.NameAr;
                        }
                    }
                }
                _responseDTO.Result = subMedalsDtos;
                _responseDTO.Message = _stringLocalizer[SharedResourceKeys.SubMedalsRetrievedSuccessfully];
                _responseDTO.StatusEnum = StatusEnum.Success;
                _responseDTO.TotalPages = subMedalsDtos.TotalPages;
                _responseDTO.PageSize = subMedalsDtos.PageSize;
                _responseDTO.PageIndex = subMedalsDtos.PageIndex;
                _responseDTO.TotalPages = subMedalsDtos.TotalPages;

                _responseDTO.Result = subMedalsDtos;

                return _responseDTO;
            }
            catch (Exception ex)
            {

                var message = ex?.InnerException?.Message ?? ex.Message;
                _responseDTO.Message = message;
                _responseDTO.StatusEnum = StatusEnum.Failed;
                return _responseDTO;

            }

        }

        private async Task<GetSubMedalByIdDto?> GetSubMedalById(GetSubMedalByIdQuery request)
        {



            var subMedalsDtos = await _unitOfWork
                .Repository<SubMedal>()
                .GetAllAsTracking(x => x.Id == request.SubMedalId && x.State == State.NotDeleted)
                .Select(x => new GetSubMedalByIdDto
                {
                    MedalId = x.MedalId,
                    SubMedalId = x.Id,
                    Name = x.Medal.Name,
                    CategoryName = x.Medal.Category.Name,
                    giving_Time = x.Medal.giving_Time,
                    NumberMedal = x.Number,
                    NumberGivenMedal = x.avalible_For == Avalible_for.user ?
                           x.Users.Count(x => x.medal) : x.Orgs.Count(o => o.Medal),
                    Description = x.Medal.Description,
                    Year = x.Medal.Year,
                    TotalItems = x.avalible_For == Avalible_for.user ?
                           x.Users.Count() : x.Orgs.Count(),

                    subMedals = x.avalible_For == Avalible_for.user ?
                                x.Users.Where(s => s.State == State.NotDeleted && s.SubMedal.Owner == _loggedInUserId)
                                //.OrderBy(us => us.Userid) // Ensure consistent ordering.
                                .Skip((request.PageNumber == 0 ? 1 : request.PageNumber - 1) * request.PageSize) // Skip items for pagination
                                .Take(request.PageSize == 0 ? 10 : request.PageSize) // Take only the required number of items
                               .Select(us => new SubMedalByIDto
                               {
                                   UserOrOrgId = us.Userid,
                                   avalible_For = Avalible_for.user,
                                   LastDate = us.SubMedal.LastDate,
                                   available = !us.medal,
                               }).ToList()
                                                               :
                                x.Orgs.Where(s => s.State == State.NotDeleted && s.SubMedal.Owner == _loggedInUserId)
                              .Skip((request.PageNumber == 0 ? 1 : request.PageNumber - 1) * request.PageSize) // Skip items for pagination
                                .Take(request.PageSize == 0 ? 10 : request.PageSize) //Take only the required number of items
                                 .Select(us => new SubMedalByIDto
                                 {
                                     UserOrOrgId = us.Orgid,
                                     avalible_For = Avalible_for.org,
                                     LastDate = us.SubMedal.LastDate,
                                     available = !us.Medal,
                                 }).ToList(),
                    PageIndex = request.PageNumber == 0 ? 1 : request.PageNumber,
                    PageSize = request.PageSize == 0 ? 10 : request.PageSize,
                })
                .FirstOrDefaultAsync();
            return subMedalsDtos;


        }

        private async Task<GetOrgHierarchyByIdsResponse> GetOrgs(List<string> ids)
        {
            var getOrgHierarchysByIdsRequest = new GetOrgHierarchysByIdsRequest();
            getOrgHierarchysByIdsRequest.OrgId.AddRange(ids);
            var orgs = await _orgProtoService.GetOrgHierarchysByIdsAsync(getOrgHierarchysByIdsRequest);
            return orgs;
        }

        private async Task<GetAllUsersByIdsResponse> GetUsers(List<string> ids)
        {
            var getAllUsersByIdsRequest = new GetAllUsersByIdsRequest();
            getAllUsersByIdsRequest.UserIds.AddRange(ids);
            var usersByIdsResponse = await _userProtoServiceClient.GetAllUsersByIdsAsync(getAllUsersByIdsRequest);
            return usersByIdsResponse;
        }
    }
}
