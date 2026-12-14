using ControlPanel.ORGHierararchy.Protos;
using DynamicWorkflow.Workflow.Application.Protos;
using System.Linq;

namespace _4EPlatform.Application.Features.Medals.Query.GetById
{
    public class GetMedalByIdQueryHandler : IRequestHandler<GetMedalByIdQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IResponseHelper _responseHelper;
        private readonly UserProtoService.UserProtoServiceClient _userProtoServiceClient;
        private readonly OrgProtoService.OrgProtoServiceClient _orgProtoServiceClient;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetMedalByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IResponseHelper responseHelper,
            UserProtoService.UserProtoServiceClient userProtoServiceClient,
            OrgProtoService.OrgProtoServiceClient orgProtoServiceClient,
            IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _responseHelper = responseHelper;
            _userProtoServiceClient = userProtoServiceClient;
            _orgProtoServiceClient = orgProtoServiceClient;
            _stringLocalizer = stringLocalizer;
        }

        public async Task<ResponseDTO> Handle(GetMedalByIdQuery request, CancellationToken cancellationToken)
        {

            var medal = await _unitOfWork.Repository<Medal>()
                 .GetAllAsTracking(a => a.Id == request.Id && a.State != State.Deleted)
                 .FirstOrDefaultAsync();

            if (medal == null)
            {

                return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.NotFound]);

            }
            else
            {

                var medalMapped = _mapper.Map<GetMedalByIdDto>(medal);

                var owners = await GetUsers(medalMapped.SubMedals.Select(a => a.Owner.ToString()).ToList());
                var users = await GetUsers(medalMapped.SubMedals.SelectMany(a=> a.Users).Select(a => a.Userid.ToString()).ToList());




                foreach (var subMedal in medalMapped.SubMedals)
                {

                    var data = await GetOrgs(subMedal.Orgs.Select(x => x.Orgid.ToString()).ToList());
                    if (data.Orgs.Count() > 0)
                    {

                        subMedal.Orgs = GetOrGDto(data);

                    }



                        foreach (var item in subMedal.Users)
                        {

                            item.UserName = users.Users.Where(x=> x.UserId.ToLower() == item.Userid.ToString().ToLower()).Select(user =>$"{ user?.FirstName + " " + user?.SecondName + " " + user?.ThirdName + " " + user?.FourthName}").FirstOrDefault();
                        }

                        subMedal.OwnerName = owners.Users.Where(x => x.UserId.ToLower() == subMedal.Owner.ToString().ToLower()).Select(user => $"{user?.FirstName + " " + user?.SecondName + " " + user?.ThirdName + " " + user?.FourthName}").FirstOrDefault();

                    

                }

                return _responseHelper.RetrievedSuccessfully(medalMapped, _stringLocalizer[SharedResourceKeys.MedalIsRetrievedSuccessfully]);

            }
        }


        private async Task<GetAllUsersByIdsResponse> GetUsers(List<string> ids)
        {
            var getAllUsersByIdsRequest = new GetAllUsersByIdsRequest();
            getAllUsersByIdsRequest.UserIds.AddRange(ids);
            var usersByIdsResponse = await _userProtoServiceClient.GetAllUsersByIdsAsync(getAllUsersByIdsRequest);
            return usersByIdsResponse;
        }


        private async Task<GetOrgHierarchyByIdsResponse> GetOrgs(List<string> ids)
        {
            var getOrgHierarchysByIdsRequest = new GetOrgHierarchysByIdsRequest();
            getOrgHierarchysByIdsRequest.OrgId.AddRange(ids);
            var orgs = await _orgProtoServiceClient.GetOrgHierarchysByIdsAsync(getOrgHierarchysByIdsRequest);
            return orgs;
        }


        private List<OrgDto> GetOrGDto(GetOrgHierarchyByIdsResponse data)
        {
            var list = new List<OrgDto>();

            list = data.Orgs.Select(x => new OrgDto
            {
                Orgid = Guid.TryParse(x.Id, out var s) ? s : Guid.Empty,
                OrgNameAr = x.NameAr,
                OrgNameEn = x.NameAr


            }).ToList();


            return list;
        }
    }
}
