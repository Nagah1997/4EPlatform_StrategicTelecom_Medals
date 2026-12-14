
namespace _4EPlatform.Application.Validation
{
    public class PostCategoryValidation : AbstractValidator<PostCategoryCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PostCategoryValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_stringLocalizer[SharedResourceKeys.TheCombinationOfNameArAndNameEnMustBeUnique]);

        }
        private bool IsUniqueNameCombination(PostCategoryCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<Category>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingAgreement = repository.GetAllAsTracking(x =>
                                     (x.Name == command.DTO.Name) &&
                                     x.State != State.Deleted).FirstOrDefault();

            return existingAgreement == null;
        }
    }
}
