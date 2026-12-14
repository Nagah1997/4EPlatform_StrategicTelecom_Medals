namespace _4EPlatform.Application.Features.Medals.Query.GetAllMedalByCategoryId
{
    public class GetAllMedalByCategoryIdQueryHandler(IUnitOfWork unitOfWork,
        IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer) : IRequestHandler<GetAllMedalbyCategoryIdQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IResponseHelper _responseHelper = responseHelper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;

        private ResponseDTO _responseDTO = new ResponseDTO();
        public async Task<ResponseDTO> Handle(GetAllMedalbyCategoryIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                #region Filter
                var filterConditions = new Dictionary<Expression<Func<Medal, bool>>, bool>();

                if (!string.IsNullOrEmpty(request.Title))
                {
                    filterConditions.Add(x => x.Name == request.Title ||
                                              x.Name.Contains(request.Title)
                                              , true);
                }
                #endregion

                var medals = await _unitOfWork.Repository<Medal>()
                    .GetAllAsTracking(x => x.CategoryId == request.CategoryId && x.State == State.NotDeleted)
                    .ApplyFilters(filterConditions, request.PageNumber, request.PageSize, ref _responseDTO)
                    .ToListAsync();

                if (medals.Count() <= 0)
                {
                    return _responseHelper.FailedToSave($"Medal with Category ID {request.CategoryId} not found.");
                }

                var allMedalsMapped = medals.Select(x => new MedalsByCategoryIdDto
                {

                    Id = x.Id,
                    Name = x.Name,
                    CreatedOn = x.CreatedOn,
                    IsDraft = x.IsDraft,
                    TotalMedalsCount = x.SubMedals.Sum(subMedal => subMedal.Number),
                    Owner = x.SubMedals.Select(x => x.Owner).FirstOrDefault(),
                    GivingTime = x.giving_Time.ToString()
                })
                    .ToList();

                return _responseHelper.RetrievedSuccessfully(allMedalsMapped, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully], ref _responseDTO);
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while updating the medal: {ex.Message}");
            }
        }

    }
}
