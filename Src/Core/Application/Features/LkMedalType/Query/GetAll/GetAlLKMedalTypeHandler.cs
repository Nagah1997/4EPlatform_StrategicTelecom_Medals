
namespace _4EPlatform.Application.Features.LkMedalType.Query.GetAll
{
    public class GetAlLKMedalTypeHandler : IRequestHandler<GetAlLKMedalTypeQuery, ResponseDTO>
    {
        #region Fields
        private readonly IUnitOfWork _repository;
        private IResponseHelper _responseDTO;

        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        #endregion
        #region Constructor
        public GetAlLKMedalTypeHandler(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork repository, IResponseHelper response)
        {
            _stringLocalizer = stringLocalizer;
            _repository = repository;
            _responseDTO = response;

        }
        #endregion
        #region Handler
        public async Task<ResponseDTO> Handle(GetAlLKMedalTypeQuery request, CancellationToken cancellationToken)
        {
            var listLK_MedalType = await _repository.Repository<LK_MedalType>().GetAllNoTracking().
                Select(item => new GetLKGivingTimeDTO
                {
                    Id = item.Id,
                    NameAr = item.NameAr,
                    NameEn = item.NameEn,
                    IsSeed = item.IsSeed,
                }).ToListAsync(cancellationToken);

            if (listLK_MedalType == null || listLK_MedalType.Count <= 0)
                return _responseDTO.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);


            return _responseDTO.RetrievedSuccessfully(listLK_MedalType, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
        }
        #endregion

    }
}
