using _4EPlatform.Application.Features.LKGivingTime.Command.DTO;
using _4EPlatform.Domain.Models.lookup;

namespace _4EPlatform.Application.Features.LKNotification.Query.GetById
{
    public class GetByLKGivingTimeQueryHandler : IRequestHandler<GetByIdLKGivingTimeQuery, ResponseDTO>
    {
        #region Fields
        private readonly IUnitOfWork _repository;
        private IResponseHelper _responseDTO;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        #endregion
        #region Constructor
        public GetByLKGivingTimeQueryHandler(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork repository, IMapper mapper, IResponseHelper response)
        {
            _stringLocalizer = stringLocalizer;
            _repository = repository;
            _responseDTO = response;
            _mapper = mapper;
        }
        #endregion
        #region Handler
        public async Task<ResponseDTO> Handle(GetByIdLKGivingTimeQuery request, CancellationToken cancellationToken)
        {
            var LKGiving_time = await _repository.Repository<LK_Giving_time>().GetAllAsNoTracking(e => e.Id == request.Id).FirstOrDefaultAsync();

            if (LKGiving_time == null)
                return _responseDTO.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

            var LKGiving_timeMapper = _mapper.Map<LK_GivingTimeDTO>(LKGiving_time);

            return _responseDTO.RetrievedSuccessfully(LKGiving_timeMapper, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
        }
        #endregion

    }
}
