using _4EPlatform.Application.Features.LKNotification.Query.DTO;
using _4EPlatform.Domain.Models.lookup;

namespace _4EPlatform.Application.Features.LKNotification.Query.GetAll
{
    public class GetAlLKGivingTimeHandler : IRequestHandler<GetAlLKGivingTimeDTOQuery, ResponseDTO>
    {
        #region Fields
        private readonly IUnitOfWork _repository;
        private IResponseHelper _responseDTO;

        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        #endregion
        #region Constructor
        public GetAlLKGivingTimeHandler(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork repository, IResponseHelper response)
        {
            _stringLocalizer = stringLocalizer;
            _repository = repository;
            _responseDTO = response;

        }
        #endregion
        #region Handler
        public async Task<ResponseDTO> Handle(GetAlLKGivingTimeDTOQuery request, CancellationToken cancellationToken)
        {
            var listLK_Giving_time = await _repository.Repository<LK_Giving_time>().GetAllNoTracking().
                Select(item => new GetLKGivingTimeDTO
                {
                    Id = item.Id,
                    NameAr = item.NameAr,
                    NameEn = item.NameEn,
                }).ToListAsync();

            if (listLK_Giving_time == null)
                return _responseDTO.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);


            return _responseDTO.RetrievedSuccessfully(listLK_Giving_time, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully]);
        }
        #endregion
    }

}

