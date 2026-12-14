using _4EPlatform.Application.Features.Medals.Query.GetAllMedalByCategoryId;

namespace _4EPlatform.Application.Services.MedalsServices
{
    public class MedalService : MedalProtoService.MedalProtoServiceBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActionDescriptorCollectionProvider _actionDescriptorCollectionProvider;
        public ResponseDTO _responseDTO;
        public Guid _loggedInUserId;
        public MedalService(IMediator mediator, IMapper mapper,
                          IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor,
                          IActionDescriptorCollectionProvider actionDescriptorCollectionProvider)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _responseDTO = new ResponseDTO();
            _mapper = mapper;
            _actionDescriptorCollectionProvider = actionDescriptorCollectionProvider;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }


        public async override Task<GetAllMedalbyCategoryResponse> GetAllMedalbyCategoryId(GetAllMedalbyCategoryIdRequest request, ServerCallContext context)
        {
            var response = new GetAllMedalbyCategoryResponse();
            try
            {
                var categoryId = Guid.TryParse(request.CategoryId, out Guid parsedId) ? parsedId : Guid.Empty;

                var medals = await _mediator.Send(new GetAllMedalbyCategoryIdQuery
                {
                    CategoryId = categoryId,
                    Title = request.Title ?? "",
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                });

                var responseMapped = _mapper.Map<List<GetAllMedalbyCategoryIdProto>>(medals.Result);

                response.AllMedals.AddRange(responseMapped);
                response.PageSize = medals.PageSize;
                response.PageNumber = medals.PageIndex;
                response.TotalItems = medals.TotalItems;
                response.TotalPages = medals.TotalPages;
                response.CategoryName = _unitOfWork.Repository<Category>().GetAllAsNoTracking(x => x.Id == categoryId).FirstOrDefault()?.Name ?? "";
                return await Task.FromResult(response);
            }
            catch (Exception)
            {

                return await Task.FromResult(response);

            }
        }

        public async override Task<GetAllMedalResponse> GetAllMedal(GetAllMedalRequest request, ServerCallContext context)
        {
            var Response = new GetAllMedalResponse();

            try
            {
                #region Filter
                var filterConditions = new Dictionary<Expression<Func<AllMedal, bool>>, bool>();


                #endregion




                var query = _unitOfWork.Repository<SubMedal>().GetAllAsTracking(x => string.IsNullOrEmpty(request.Search) ? true : x.Medal.Name == request.Search || x.Medal.Name.Contains(request.Search))


                    .SelectMany(sm => sm.Users.Where(u => u.medal)
                        .Select(u => new AllMedal
                        {
                            Id = u.Id.ToString(),
                            Name = u.SubMedal.Medal.Name,
                            UserId = u.Userid.ToString(),
                            Date = u.UpdatedOn.ToString() ?? "",
                            CreatedOn = u.CreatedOn.ToString() ?? "",
                            ImageName = u.SubMedal.Medal.imagename ?? "",
                            ImagePath = u.SubMedal.Medal.Imagepath ?? "",
                            MedalTypeName = u.SubMedal.Medal.LK_MedalType != null ? u.SubMedal.Medal.LK_MedalType.NameAr : "Not Classfication",
                            Type = (int)Avalible_for.user,
                            IsOrg = false,


                        }))
                    .Union(
                        _unitOfWork.Repository<SubMedal>().GetAllAsTracking(x => string.IsNullOrEmpty(request.Search) ? true : x.Medal.Name == request.Search || x.Medal.Name.Contains(request.Search))
                        .SelectMany(sm => sm.Orgs.Where(o => o.Medal)
                            .Select(o => new AllMedal
                            {
                                Id = o.Id.ToString(),
                                Name = o.SubMedal.Medal.Name,
                                UserId = o.Orgid.ToString(),
                                Date = o.UpdatedOn.ToString() ?? "",
                                CreatedOn = o.CreatedOn.ToString() ?? "",
                                ImageName = o.SubMedal.Medal.imagename ?? "",
                                ImagePath = o.SubMedal.Medal.Imagepath ?? "",
                                Type = (int)Avalible_for.org,
                                IsOrg = true,
                                MedalTypeName = o.SubMedal.Medal.LK_MedalType != null ? o.SubMedal.Medal.LK_MedalType.NameAr : "Not Classfication"
                            }))
                    );

                query = request.Arrange != 0 ? (request.Arrange == 1 ? query.OrderBy(x => x.Date) : query.OrderByDescending(x => x.Date)) : query;

                query = query.ApplyFilters(filterConditions, request.PageNumber, request.PageSize, ref _responseDTO);







                if (!query.Any())
                {



                    Response.Message = "No Medals Found";
                    Response.StatusEnum = (int)StatusEnum.Failed;


                    return await Task.FromResult(Response);
                }

                Response.AllMedals.AddRange(query);
                Response.PageNumber = _responseDTO.PageIndex;
                Response.PageSize = _responseDTO.PageSize;
                Response.TotalItems = _responseDTO.TotalItems;
                Response.TotalPages = _responseDTO.TotalPages;

                Response.Message = "Retrieved Successfully";
                Response.StatusEnum = (int)StatusEnum.Success;

                return await Task.FromResult(Response);
            }
            catch (Exception ex)
            {
                Response.Message = ex.Message;
                Response.StatusEnum = (int)StatusEnum.Failed;
                return await Task.FromResult(Response);
            }
        }
        public async override Task<GetMedalOrgCountResponse> GetMedalOrgCount(GetMedalOrgCountRequest request, ServerCallContext context)
        {
            var Response = new GetMedalOrgCountResponse();



            #region Filter
            var filterConditions = new Dictionary<Expression<Func<MedalOrgCount, bool>>, bool>();


            #endregion

            try
            {
                var medalCountsPerOrg = _unitOfWork.Repository<Org>()
                    .GetAllAsTracking()
                    .Where(o => o.Medal) // فقط الأوسمة الممنوحة
                    .GroupBy(o => o.Orgid)
                    .Select(group => new
                    {
                        OrgId = group.Key,
                        MedalCount = group.Count()
                    })
                .ToList();
                var ListProto = new List<MedalOrgCount>();
                foreach (var org in medalCountsPerOrg)
                {

                    var MedalOrgProto = new MedalOrgCount();
                    MedalOrgProto.OrgId = org.OrgId.ToString();


                    MedalOrgProto.Count = org.MedalCount;
                    ListProto.Add(MedalOrgProto);


                }


                var query = ListProto.AsQueryable().ApplyFilters(filterConditions, request.PageNumber, request.PageSize, ref _responseDTO);


                if (!query.Any())
                {


                    Response.Message = "No Medals Found";
                    Response.StatusEnum = (int)StatusEnum.Failed;

                }

                Response.MedalOrgCount.AddRange(query);
                Response.PageNumber = _responseDTO.PageIndex;
                Response.PageSize = _responseDTO.PageSize;
                Response.TotalItems = _responseDTO.TotalItems;
                Response.TotalPages = _responseDTO.TotalPages;

                Response.Message = "Retrieved Successfully";
                Response.StatusEnum = (int)StatusEnum.Success;

                return await Task.FromResult(Response);
            }
            catch (Exception ex)
            {
                Response.Message = ex.Message;
                Response.StatusEnum = (int)StatusEnum.Failed;
                return await Task.FromResult(Response);
            }

        }

    }

}


