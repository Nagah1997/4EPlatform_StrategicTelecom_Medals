namespace _4EPlatform.Application.Features.Categories.Command.Delete
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public DeleteCategoryHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<ResponseDTO> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var IsUsedCategory = _unitOfWork.Repository<Medal>().GetAllAsTracking(x => x.State == State.NotDeleted && x.CategoryId == request.Id).Any();
                if (IsUsedCategory)
                {
                    return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.ThisCategoryUsedInMedals]);

                }
                var categoryOld = _unitOfWork.Repository<Category>().GetAllAsNoTracking(x => x.State == State.NotDeleted && x.Id == request.Id).FirstOrDefault();
                if (categoryOld == null)
                {
                    return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

                }

                categoryOld.State = State.Deleted;
                await _unitOfWork.Repository<Category>().UpdateAsync(categoryOld);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return _responseHelper.SavedSuccessfully(categoryOld.Id, _stringLocalizer[SharedResourceKeys.DeletedSuccessfully]);

            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave(ex.Message);
            }
        }
    }
}