namespace _4EPlatform.Application.Features.MedalKpi.Query.Medalcount
{
         public class MedalCategoryCountHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper) : IRequestHandler<MedalCategoryCountQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;

        public async Task<ResponseDTO> Handle(MedalCategoryCountQuery request, CancellationToken cancellationToken)
        {

            try
            {
                var medalCounts = await _unitOfWork.Repository<Medal>()
                    .GetAllAsTracking()
                    .GroupBy(m => m.Category) // غروب حسب نوع الوسام
                    .Select(group => new
                    {
                        Category = group.Key,
                        Count = group.Count()
                    })
                    .ToListAsync(cancellationToken);

                return _responseHelper.RetrievedSuccessfully(medalCounts, "RetrievedSuccessfully");
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while retrieving medal counts: {ex.Message}");
            }
        }
    }
}