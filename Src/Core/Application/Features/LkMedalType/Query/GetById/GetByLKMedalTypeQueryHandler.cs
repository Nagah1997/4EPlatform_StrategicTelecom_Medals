using _4EPlatform.Application.Features.LkMedalType.Query.DTO;

namespace _4EPlatform.Application.Features.LkMedalType.Query.GetById
{
    public class GetByLKMedalTypeQueryHandler : IRequestHandler<GetByIdLKMedalTypeQuery, ResponseDTO>
    {
        #region Fields
        private readonly IUnitOfWork _repository;
        private IResponseHelper _responseDTO;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        #endregion
        #region Constructor
        public GetByLKMedalTypeQueryHandler(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork repository, IResponseHelper response)
        {
            _stringLocalizer = stringLocalizer;
            _repository = repository;
            _responseDTO = response;

        }
        #endregion
        #region Handler
        public async Task<ResponseDTO> Handle(GetByIdLKMedalTypeQuery request, CancellationToken cancellationToken)
        {
            var LK_MedalType = await _repository.Repository<LK_MedalType>().GetAllAsNoTracking(e => e.Id == request.Id).FirstOrDefaultAsync();

            if (LK_MedalType == null)
                return _responseDTO.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

            var LK_MedalTypeMapper = new GetLKMedakTypeDTO()
            {
                Id = LK_MedalType.Id,
                NameAr = LK_MedalType.NameAr,
                NameEn = LK_MedalType.NameEn,
                IsSeed = LK_MedalType.IsSeed,
            };

            return _responseDTO.RetrievedSuccessfully(LK_MedalTypeMapper, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
        }
        #endregion

    }
}
