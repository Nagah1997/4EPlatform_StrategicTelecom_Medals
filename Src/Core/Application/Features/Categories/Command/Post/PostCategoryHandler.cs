namespace _4EPlatform.Application.Features.Categories.Command.Post
{
    public class PostCategoryHandler : IRequestHandler<PostCategoryCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        public readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public PostCategoryHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
        }
        public async Task<ResponseDTO> Handle(PostCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var validator = new PostCategoryValidation(_unitOfWork, _stringLocalizer);
                var validation = validator.Validate(request);
                if (!validation.IsValid)
                    return _responseHelper.FailedToSave(string.Join(" ", validation.Errors.Select(n => n.ErrorMessage).ToList()));
                var CategoryObg = new Category
                {
                    Name = request.DTO.Name,

                };
                await _unitOfWork.Repository<Category>().AddAsync(CategoryObg);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return _responseHelper.SavedSuccessfully(CategoryObg.Id, _stringLocalizer[SharedResourceKeys.AddedSuccessfully]);

            }

            catch (Exception ex)
            {

                var message = ex?.InnerException?.Message ?? ex.Message;


                return _responseHelper.FailedToSave(message);
            }
        }
    }
}
