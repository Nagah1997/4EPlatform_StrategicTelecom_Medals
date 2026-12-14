namespace _4EPlatform.Application.Features.MedalKpi.Query.Medalcount
{
    public class SubMedalCountHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer) : IRequestHandler<SubMedalCountQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;

        public async Task<ResponseDTO> Handle(SubMedalCountQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // Get the medal and related data using lazy loading
                var SubMedal = _unitOfWork.Repository<SubMedal>()
                    .GetAllAsTracking()
                    .Count();


                return _responseHelper.RetrievedSuccessfully(SubMedal, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while deleting the medal: {ex.Message}");
            }
        }
    }
}