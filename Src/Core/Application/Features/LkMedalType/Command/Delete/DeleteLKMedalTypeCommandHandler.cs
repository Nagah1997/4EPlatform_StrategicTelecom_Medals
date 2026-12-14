namespace _4EPlatform.Application.Features.LkMedalType.Command.Delete
{
    public class DeleteLKMedalTypeCommandHandler : IRequestHandler<DeleteLKMedalTypeCommand, ResponseDTO>
    {
        private readonly IResponseHelper _responseHelper;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public DeleteLKMedalTypeCommandHandler(IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _responseHelper = responseHelper;
            _unitOfWork = unitOfWork;

        }

        public async Task<ResponseDTO> Handle(DeleteLKMedalTypeCommand request, CancellationToken cancellationToken)
        {
            var LK_MedalType = await _unitOfWork.Repository<LK_MedalType>().GetAllAsTracking(e => e.Id == request.Id).FirstOrDefaultAsync();



            if (LK_MedalType == null)
                return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

            if (LK_MedalType.IsSeed)
                return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.CanNotDeleteThisTypeAsItsSeeded]);

            LK_MedalType.State = State.Deleted;

            await _unitOfWork.Repository<LK_MedalType>().UpdateAsync(LK_MedalType);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.DeletedSuccessfully]);
        }

    }

}

