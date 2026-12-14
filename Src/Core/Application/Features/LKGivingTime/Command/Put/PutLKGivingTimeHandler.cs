using _4EPlatform.Application.Features.LKGivingTime.Validation;
using _4EPlatform.Domain.Models.lookup;

namespace _4EPlatform.Application.Features.LKNotification.Command.Put
{
    public class PutLKGivingTimeHandler : IRequestHandler<PutLKGivingTimeCommand, ResponseDTO>
    {
        private readonly IResponseHelper _responseHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PutLKGivingTimeHandler(IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _stringLocalizer = stringLocalizer;
            _responseHelper = responseHelper;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDTO> Handle(PutLKGivingTimeCommand request, CancellationToken cancellationToken)
        {
            var validator = new PutLK_GivingTimeValidator(_unitOfWork, _stringLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return _responseHelper.FailedToSave(string.Join("-", validation.Errors.Select(n => n.ErrorMessage).ToList()));

            var LK_Giving_time = await _unitOfWork.Repository<LK_Giving_time>().GetAllAsTracking(e => e.Id == request.Id).FirstOrDefaultAsync();
            if (LK_Giving_time == null)
                return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

            var LK_Giving_timeMap = _mapper.Map(request.DTO, LK_Giving_time);

            await _unitOfWork.Repository<LK_Giving_time>().UpdateAsync(LK_Giving_timeMap);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.UpdateSuccessfully]);
        }
    }
}
