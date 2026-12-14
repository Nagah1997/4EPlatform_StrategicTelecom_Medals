

namespace _4EPlatform.Application.Validation
{
    public class PutCategoryValidation : AbstractValidator<PutCategoryCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PutCategoryValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_stringLocalizer[SharedResourceKeys.TheCombinationOfNameArAndNameEnMustBeUnique]);

        }
        private bool IsUniqueNameCombination(PutCategoryCommand command)
        {
            var existingAgreement = _unitOfWork.Repository<Category>().GetAllAsTracking(x =>
               (x.Name == command.DTO.Name) &&
                x.State != State.Deleted && x.Id != command.Id).FirstOrDefault();

            return existingAgreement == null;
        }
    }
}
