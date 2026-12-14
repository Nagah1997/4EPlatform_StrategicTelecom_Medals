namespace _4EPlatform.Application.Features.Categories.Command.Put
{
    public class PutCategoryHandler : IRequestHandler<PutCategoryCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public PutCategoryHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<ResponseDTO> Handle(PutCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var validator = new PutCategoryValidation(_unitOfWork, _stringLocalizer);
                var validation = validator.Validate(request);
                if (!validation.IsValid)
                    return _responseHelper.FailedToSave(string.Join(" ", validation.Errors.Select(n => n.ErrorMessage).ToList()));
                var categoryOld = _unitOfWork.Repository<Category>().GetAllAsNoTracking(x => x.State == State.NotDeleted && x.Id == request.Id).FirstOrDefault();
                if (categoryOld == null)
                {
                    return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

                }

                categoryOld.Name = request.DTO.Name;
                await _unitOfWork.Repository<Category>().UpdateAsync(categoryOld);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return _responseHelper.SavedSuccessfully(categoryOld.Id, _stringLocalizer[SharedResourceKeys.AddedSuccessfully]);

            }
            catch
            {
                return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.FailedToSave]);
            }
        }
    }
}
