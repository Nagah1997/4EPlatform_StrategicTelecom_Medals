using DynamicWorkflow.Workflow.Application.Protos;

namespace _4EPlatform.Application.Features.Medals.Query.GetAllMedalLoggedInUserHandler
{
    public class GetAllMedalLoggedInUserHandler : IRequestHandler<GetAllMedalLoggedInUserQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ResponseDTO _responseDTO;
        private readonly UserProtoService.UserProtoServiceClient _userProtoServiceClient;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;


        public GetAllMedalLoggedInUserHandler(IUnitOfWork unitOfWork, UserProtoService.UserProtoServiceClient protoServiceClient, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _responseDTO = new ResponseDTO();
            _userProtoServiceClient = protoServiceClient;
            _stringLocalizer = stringLocalizer;

        }
        public async Task<ResponseDTO> Handle(GetAllMedalLoggedInUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var GetAllMedalLoggedInUser = await _unitOfWork.Repository<User>().GetAllAsTracking(x => x.Userid == request.UserId && x.medal == true && x.State == State.NotDeleted, request.PageNumber, request.PageSize, ref _responseDTO).Select(x => new GetLoggedInuserMedalDto
                {
                    SubMedalId = x.SubMedalId,
                    Name = x.SubMedal.Medal.Name,
                    UserId = x.Userid,
                    imagename = x.SubMedal.Medal.imagename,
                    Imagepath = x.SubMedal.Medal.Imagepath,
                    GivenDate = x.UpdatedOn,
                    MedalTypeAr = x.SubMedal.Medal.LK_MedalType != null ? x.SubMedal.Medal.LK_MedalType.NameAr : "لم يصنف",
                    MedalTypeEn = x.SubMedal.Medal.LK_MedalType != null ? x.SubMedal.Medal.LK_MedalType.NameEn : "Not Classification"
                }).ToListAsync();
                if (!GetAllMedalLoggedInUser.Any())
                {
                    _responseDTO.Message = _stringLocalizer[SharedResourceKeys.MedalLoggedinuserNotFount];
                    _responseDTO.StatusEnum = StatusEnum.Failed;
                    return _responseDTO;

                }
                foreach (var item in GetAllMedalLoggedInUser)
                {
                    item.Username = await GetUsers(item.UserId.ToString());

                }


                _responseDTO.Result = GetAllMedalLoggedInUser;
                _responseDTO.Message = _stringLocalizer[SharedResourceKeys.MedalLoggedinuserRetrievedSuccessfully];
                _responseDTO.StatusEnum = StatusEnum.Success;
                return _responseDTO;

            }
            catch (Exception ex)
            {
                _responseDTO.Message = ex.Message;
                _responseDTO.StatusEnum = StatusEnum.FailedToSave;
                return _responseDTO;
            }
        }
        private async Task<string> GetUsers(string? id)
        {
            List<string> ids = new List<string>() { id ?? "" };

            var getAllUsersByIdsRequest = new GetAllUsersByIdsRequest();
            getAllUsersByIdsRequest.UserIds.AddRange(ids);
            var usersByIdsResponse = await _userProtoServiceClient.GetAllUsersByIdsAsync(getAllUsersByIdsRequest);
            string? users = usersByIdsResponse.Users.Select(x => x.FirstName + " " + x.SecondName + " " + x.ThirdName + " " + x.FourthName).FirstOrDefault();
            return users ?? "";
        }
    }
}







