namespace _4EPlatform.Application.Features.Delete.Command.Delete
{
    public class DeleteMedalHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer) : IRequestHandler<DeleteMedalCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;

        public async Task<ResponseDTO> Handle(DeleteMedalCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Get the medal and related data using lazy loading
                var medal = _unitOfWork.Repository<Medal>()
                    .GetAllAsTracking(m => m.Id == request.MedalId)
                    .FirstOrDefault();

                if (medal == null)
                    return _responseHelper.FailedToSave("Medal not found.");

                // Soft delete the medal
                medal.State = State.Deleted;

                // Soft delete SubMedals and their related Users and Orgs
                if (medal.SubMedals != null)
                {
                    foreach (var subMedal in medal.SubMedals)
                    {
                        subMedal.State = State.Deleted;
                        await _unitOfWork.Repository<SubMedal>().UpdateAsync(subMedal);
                        if (subMedal.Users != null)
                        {
                            foreach (var user in subMedal.Users)
                            {
                                user.State = State.Deleted;
                                await _unitOfWork.Repository<User>().UpdateAsync(user);
                            }
                        }
                        if (subMedal.Orgs != null)
                        {
                            foreach (var org in subMedal.Orgs)
                            {
                                org.State = State.Deleted;
                                await _unitOfWork.Repository<Org>().UpdateAsync(org);
                            }
                        }

                    }
                }

                // Update in the database
                await _unitOfWork.Repository<Medal>().UpdateAsync(medal);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.DeletedSuccessfully]);
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while deleting the medal: {ex.Message}");
            }
        }
    }
}