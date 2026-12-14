namespace _4EPlatform.Application.Features.MedalKpi.Query.Medalcount
{
    public class MedalCountHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer) : IRequestHandler<MedalCountQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;

        public async Task<ResponseDTO> Handle(MedalCountQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // Get the medal and related data using lazy loading
                var medal = await _unitOfWork.Repository<Medal>()
                    .GetAllAsTracking()
                    .CountAsync();


                return _responseHelper.RetrievedSuccessfully(medal, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
            }
            catch
            {
                return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.FailedToSave]);
            }
        }
    }
}