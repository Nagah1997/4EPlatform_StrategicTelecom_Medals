namespace _4EPlatform.Application.Features.MedalKpi.Query.MedalKpi
{

    public class MedalKpiHandler : IRequestHandler<MedalKpiQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IResponseHelper _responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public MedalKpiHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _stringLocalizer = stringLocalizer;


        }



        public async Task<ResponseDTO> Handle(MedalKpiQuery request, CancellationToken cancellationToken)
        {

            try
            {
                var medal = await _unitOfWork.Repository<Medal>()
        .GetAllAsTracking()
        .CountAsync();
                var medalCountsPerOrg = await _unitOfWork.Repository<Org>()
                    .GetAllAsTracking()
                    .Where(o => o.Medal) // فقط الأوسمة الممنوحة
                    .GroupBy(o => o.Orgid)
                    .Select(group => new medalCountsPerOrg
                    {
                        OrgId = group.Key,
                        MedalCount = group.Count()
                    })
                    .ToListAsync();
                var medalCategoryCounts = await _unitOfWork.Repository<Medal>()
                  .GetAllAsTracking()
                  .GroupBy(m => m.Category) // غروب حسب نوع الوسام
                  .Select(Category => new medalCategoryCounts
                  {
                      Category = Category.Key,
                      MedalCount = Category.Count()
                  })
                  .ToListAsync();
                // Get the medal and related data using lazy loading
                var SubMedal = _unitOfWork.Repository<SubMedal>()
                    .GetAllAsTracking()
                    .Count();


                var DTO = new MedalKpiDTO()
                {
                    SubMedalCount = SubMedal,
                    MedalCount = medal,
                    medalCountsPerOrg = medalCountsPerOrg,
                    medalCategoryCounts = medalCategoryCounts

                };


                return _responseHelper.RetrievedSuccessfully(DTO, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while retrieving medal counts per org: {ex.Message}");
            }
        }

    }
}
