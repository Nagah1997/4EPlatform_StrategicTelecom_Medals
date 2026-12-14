using _4EPlatform.Application.Features.Medals.Command.Put;

namespace _4EPlatform.Application.Validation
{
    public class PostMedalValidation : AbstractValidator<MedalDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public PostMedalValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, Guid? Id)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.Name)
            .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.NameArabicNotNULL])
            .MustAsync(async (dto, name, cancellation) =>
    {
        var repository = _unitOfWork.Repository<Medal>();
        if (Id == Guid.Empty) // POST
        {
            return !await repository.GetAllNoTracking().AnyAsync(m => m.Name == name && m.State != State.Deleted, cancellation);
        }
        else // PUT
        {
            return !await repository.GetAllNoTracking().AnyAsync(m => m.Name == name && m.Id != Id && m.State != State.Deleted, cancellation);
        }
    }).WithMessage(_stringLocalizer[SharedResourceKeys.AlreadyIsExist]);





            RuleFor(x => x.SubMedals).NotNull()
    .WithMessage("Can nto be null or null ");

            //RuleFor(request => request)
            //    .Must(CheckSemi_annualSubMedalsCount).WithMessage(_stringLocalizer[SharedResourceKeys.CanNotAddMoreOrLessThanTwoSubMedalsInSemi_annuallyGivigingTime]);

            //RuleFor(request => request)
            //    .Must(CheckQuarterlySubMedalsCount).WithMessage(_stringLocalizer[SharedResourceKeys.CanNotAddMoreOrLessThanFourSubMedalsInQuarterlyGivigingTime]);
            RuleFor(x => x.Year)
    .GreaterThanOrEqualTo(DateTime.Now.Year)
     .WithMessage($"Year must be equal to or greater than {DateTime.Now.Year}.");

            RuleForEach(x => x.SubMedals)
                .Where(sub => sub != null)
                .ChildRules(sub =>
                {
                    sub.RuleFor(m => m.Number)

                    .LessThanOrEqualTo(sub => (sub.Users != null ? sub.Users.Count() : 0) + (sub.Orgs != null ? sub.Orgs.Count() : 0))
                    .WithMessage(stringLocalizer[SharedResourceKeys.numberOfGivingSubMedalShouldBeLessThanOrEqualSumUsersAndOrgs]);


                }).When(x => x.SubMedals != null);




            //RuleFor(x => x)
            //    .Must(CheckYearIsExists)
            //    .WithMessage(_stringLocalizer[SharedResourceKeys.ThisYearHaveAlreadyThisMedal]);


            RuleFor(request => request)
                .Must(CheckMonthlySubMedalsCount).WithMessage(_stringLocalizer[SharedResourceKeys.CanNotAddMoreOrlessThanTwelveSubMedalsInMonthlyGivigingTime]);
            RuleFor(request => request)
                .Must(CheckQuarterlySubMedalsCount).WithMessage(_stringLocalizer[SharedResourceKeys.CanNotAddMoreOrLessThanFourSubMedalsInQuarterlyGivigingTime]);
            RuleFor(request => request)
                .Must(CheckSemi_annualSubMedalsCount).WithMessage(_stringLocalizer[SharedResourceKeys.CanNotAddMoreOrLessThanTwoSubMedalsInSemi_annuallyGivigingTime]);
            RuleFor(request => request)
                .Must(CheckAnnuallySubMedalsCount).WithMessage(_stringLocalizer[SharedResourceKeys.CannotAddMoreThanOneSubMedalInAnnuallyGivigingTime]);

            RuleFor(request => request)
                .Must(checkDraft).WithMessage(_stringLocalizer[SharedResourceKeys.OwnerMustNotBeEmptywhenIsDraft]);
            RuleFor(request => request.SubMedals)
          .Must(CheekedAvalibleFor).WithMessage(_stringLocalizer[SharedResourceKeys.AavalibeForIsRequired]);
            RuleFor(request => request.SubMedals)
      .Must(x =>
      {
          if (x == null || x.Count == 0)
              return true;
          foreach (var item in x)
          {
              if (item.Number < 1)
              {
                  return false;
              }
              return true;
          }
          return true;
      }
                ).WithMessage(_stringLocalizer[SharedResourceKeys.NumberOFMedalISRequired]);
        }

        private bool CheekedAvalibleFor(List<PutSubMedalDto>? SubMedals)
        {
            if (SubMedals != null)

                foreach (var SubMedal in SubMedals)
                {
                    if (SubMedal.avalible_For == Avalible_for.user && (SubMedal.Users == null))
                    {
                        return false;
                    }

                    else if (SubMedal.avalible_For == Avalible_for.org && (SubMedal?.Orgs == null))
                    {
                        return false;
                    }

                    return true;


                }
            return true;



        }
        private bool CheckAnnuallySubMedalsCount(MedalDto Medal)
        {
            if (Medal.SubMedals != null)
            {
                if (Medal.giving_Time == Giving_time.Annually)
                {
                    return Medal.SubMedals.Count() == 1;
                }
            }
            return true;
        }
        private bool CheckSemi_annualSubMedalsCount(MedalDto Medal)
        {
            if (Medal.SubMedals != null)
            {
                if (Medal.giving_Time == Giving_time.Semi_annual)
                {
                    if (Medal.Year != DateTime.Now.Year)
                    {
                        return Medal.SubMedals.Count() == 2;
                    }

                    return true;
                }
            }


            return true;
        }
        private bool CheckQuarterlySubMedalsCount(MedalDto Medal)
        {

            if (Medal.SubMedals != null)
            {

                if (Medal.giving_Time == Giving_time.Quarterly)
                {
                    if (Medal.Year != DateTime.Now.Year)
                    {
                        return Medal.SubMedals.Count() == 4;
                    }
                    return true;
                }
            }

            return true;
        }
        private bool CheckMonthlySubMedalsCount(MedalDto Medal)
        {
            if (Medal.SubMedals != null)
            {

                if (Medal.giving_Time == Giving_time.Monthly)
                {

                    if (Medal.Year != DateTime.Now.Year)
                    {
                        return Medal.SubMedals.Count() == 12;
                    }
                    return true;
                }
            }

            return true;
        }

        private bool CheckYearIsExists(MedalDto Medal)
        {
            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<Medal>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingAgreement = repository.GetAllAsTracking(x =>
                                     (x.Year == Medal.Year) && x.Name == Medal.Name &&
                                     x.State != State.Deleted).FirstOrDefault();

            return existingAgreement == null;

        }


        private bool checkDraft(MedalDto Medal)
        {
            if (Medal.SubMedals != null)
            {

                if (Medal.IsDraft == false)
                {
                    foreach (var e in Medal.SubMedals)
                    {
                        if (e.Owner == Guid.Empty)

                            return false;
                        break;
                    }
                }

            };
            return true;
        }

    }
}

