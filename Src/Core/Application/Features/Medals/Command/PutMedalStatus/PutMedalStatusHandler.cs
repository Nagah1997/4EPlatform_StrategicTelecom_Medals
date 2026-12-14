namespace _4EPlatform.Application.Features.Medals.Command.PutMedalStatus
{
    public class PutMedalStatusHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer,
    IResponseHelper responseHelper,
        IHttpContextAccessor httpContextAccessor) : IRequestHandler<PutMedalStatusCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;

        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;
        public Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        public async Task<ResponseDTO> Handle(PutMedalStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var subMedalDate = _unitOfWork.Repository<SubMedal>()
                    .GetAllAsTracking(x => x.Id == request.DTO.subMedalId)
                    .Select(x => x.LastDate)
                    .FirstOrDefault();
                if (subMedalDate < DateTime.UtcNow)
                {
                    return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.SubMedalFinshed]);
                }
                if ((request.DTO.UserTableId != null && request.DTO.OrgTableId != null) || (request.DTO.UserTableId == null && request.DTO.OrgTableId == null))
                {
                    return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.PleaseDonNotSendUserAndOrg]);

                }
                if (request.DTO.UserTableId != null)
                {



                    var user = _unitOfWork.Repository<User>()
                    .GetAllAsTracking(x => x.Userid == request.DTO.UserTableId && x.SubMedalId == request.DTO.subMedalId)
                    .FirstOrDefault();
                    if (user == null)
                    {
                        return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.IDnotfoundornothavesubMedaltogive]);
                    }

                    var checkOwner = _unitOfWork.Repository<User>().GetAllAsTracking(
                   x => x.Userid == request.DTO.UserTableId &&
                   x.SubMedalId == request.DTO.subMedalId &&
                   x.SubMedal.Owner == _loggedInUserId)
                   .FirstOrDefault();

                    if (checkOwner == null)
                    {
                        return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.Younothavepermission]);
                    }



                    var checkGiving = _unitOfWork.Repository<User>().GetAllAsTracking(x => x.medal && x.SubMedalId == request.DTO.subMedalId && request.DTO.UserTableId == x.Userid)
                       .FirstOrDefault();
                    if (checkGiving != null)
                    {
                        return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.ThisUserHadGivinThisMeddals]);
                    }

                    var subMedal = user.SubMedal;


                    var medalsGivenForUsers = subMedal.Users.Where(x => x.medal == true).Select(x => x.medal).ToList().Count();
                    var medalsGivenForOrgs = subMedal.Orgs.Where(x => x.Medal == true).Select(x => x.Medal).ToList().Count();
                    var totalMedalsGiven = medalsGivenForUsers + medalsGivenForOrgs;

                    if (totalMedalsGiven >= subMedal.Number) { return _responseHelper.FailedToSave($"{_stringLocalizer[SharedResourceKeys.YoucantGiveMorethan]} {subMedal.Number}."); }
                    user.medal = true;




                    user.UpdatedOn = DateTime.Now;
                    user.UpdatedBy = _loggedInUserId;
                    await _unitOfWork.Repository<User>().UpdateAsync(user);
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitAsync();

                    return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.GivingUpdatedSuccessfully]);
                }
                else if (request.DTO.OrgTableId != null)
                {
                    var org = _unitOfWork.Repository<Org>()
                        .GetAllAsTracking(x => x.Orgid == request.DTO.OrgTableId && x.SubMedalId == request.DTO.subMedalId)
                        .FirstOrDefault();
                    if (org == null)
                    {
                        return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.ThisUserHadGivinThisMeddals]);
                    }

                    var checkOwnerForOrg = _unitOfWork.Repository<Org>().GetAllAsTracking(
                  x => x.Orgid == request.DTO.OrgTableId &&
                  x.SubMedalId == request.DTO.subMedalId &&
                  x.SubMedal.Owner == _loggedInUserId)
                  .FirstOrDefault();

                    if (checkOwnerForOrg == null)
                    {
                        return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.Younothavepermission]);
                    }
                    var subMedal = org.SubMedal;
                    var medalsGivenForUsers = subMedal.Users.Where(x => x.medal == true).Select(x => x.medal).ToList().Count();
                    var medalsGivenForOrgs = subMedal.Orgs.Where(x => x.Medal == true).Select(x => x.Medal).ToList().Count();
                    var totalMedalsGiven = medalsGivenForUsers + medalsGivenForOrgs;
                    if (totalMedalsGiven >= subMedal.Number) { return _responseHelper.FailedToSave($"{_stringLocalizer[SharedResourceKeys.YoucantGiveMorethan]} {subMedal.Number}."); }
                    org.Medal = true;
                    org.UpdatedOn = DateTime.Now;
                    org.UpdatedBy = _loggedInUserId;
                    await _unitOfWork.Repository<Org>().UpdateAsync(org);
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitAsync();

                    return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.GivingUpdatedSuccessfully]);

                }
                else
                {
                    return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.PleaseDonNotSendUserAndOrg]);
                }
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while updating the medal: {ex.Message}");
            }
        }

    }
}
