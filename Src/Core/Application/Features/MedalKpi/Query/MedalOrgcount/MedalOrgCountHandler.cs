namespace _4EPlatform.Application.Features.MedalKpi.Query.Medalcount
{
    public class MedalOrgCountHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer) : IRequestHandler<MedalOrgCountQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;


        public async Task<ResponseDTO> Handle(MedalOrgCountQuery request, CancellationToken cancellationToken)
        {

            try
            {
                var medalCountsPerOrg = await _unitOfWork.Repository<Org>()
                    .GetAllAsTracking()
                    .Where(o => o.Medal) // فقط الأوسمة الممنوحة
                    .GroupBy(o => o.Orgid)
                    .Select(group => new
                    {
                        OrgId = group.Key,
                        MedalCount = group.Count()
                    })
                    .ToListAsync(cancellationToken);

                return _responseHelper.RetrievedSuccessfully(medalCountsPerOrg, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while retrieving medal counts per org: {ex.Message}");
            }
        }

    }
}