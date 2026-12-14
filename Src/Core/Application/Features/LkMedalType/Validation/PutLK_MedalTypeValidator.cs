using _4EPlatform.Application.Features.LkMedalType.Command.Put;

namespace _4EPlatform.Application.Features.LkMedalType.Validation
{
    public class PutLK_MedalTypeValidator : AbstractValidator<PutLK_MedalTypeCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;
        public PutLK_MedalTypeValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            RuleFor(m => m.DTO.NameAr).NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.NameArabicMustNotEmpty])
                        .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.NameArabicNotNULL])
                        .Matches(@"^[\u0600-\u06FF\s\d]+$").WithMessage(_stringLocalizer[SharedResourceKeys.NameInArabicMustBeWrittenInArabicAAndCanContainNumbers]);
            RuleFor(m => m.DTO.NameEn).NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.NameEnglishMustNotEmpty])
                        .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.NameEnglishNotNULL])
                        .Matches(@"^[A-Za-z\s\d]+$").WithMessage(_stringLocalizer[SharedResourceKeys.NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers]);
            RuleFor(x => x)
            .Must(IsUniqueNameCombination)
            .WithMessage(_stringLocalizer[SharedResourceKeys.TheCombinationOfNameArAndNameEnMustBeUnique]);
        }




        private bool IsUniqueNameCombination(PutLK_MedalTypeCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<LK_MedalType>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingLK_MedalType = repository.GetAllAsTracking(x =>
     (x.NameAr == command.DTO.NameAr || x.NameEn == command.DTO.NameEn) &&
     x.State != State.Deleted && command.Id != x.Id).FirstOrDefault();

            return existingLK_MedalType == null;
        }
    }

}


