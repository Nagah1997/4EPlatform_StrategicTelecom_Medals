using _4EPlatform.Domain.Models.lookup;

namespace _4EPlatform.Application.Features.LKGivingTime.Command.Delete
{
    public class DeleteLK_GivingTimeCommandHandler : IRequestHandler<DeleteLK_GivingTimeCommand, ResponseDTO>
    {
        private readonly IResponseHelper _responseHelper;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public DeleteLK_GivingTimeCommandHandler(IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _responseHelper = responseHelper;
            _unitOfWork = unitOfWork;

        }

        public async Task<ResponseDTO> Handle(DeleteLK_GivingTimeCommand request, CancellationToken cancellationToken)
        {
            var LK_Giving_time = await _unitOfWork.Repository<LK_Giving_time>().GetAllAsTracking(e => e.Id == request.Id).FirstOrDefaultAsync();
            if (LK_Giving_time == null)
                return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);


            LK_Giving_time.State = State.Deleted;

            await _unitOfWork.Repository<LK_Giving_time>().UpdateAsync(LK_Giving_time);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.DeletedSuccessfully]);
        }

    }

}

