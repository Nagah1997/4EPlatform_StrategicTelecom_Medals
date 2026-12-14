namespace _4EPlatform.Application.Features.SubMedals.Query.GetAllSubMedals
{
    public class GetAllSubMedalsQueryHandler : IRequestHandler<GetAllSubMedalsQuery, ResponseDTO>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        public ResponseDTO _responseDTO;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public Guid _LoggedInUserId;
        public GetAllSubMedalsQueryHandler(IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IHttpContextAccessor httpContextAccessor)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _responseDTO = new ResponseDTO();
            _LoggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        }

        public async Task<ResponseDTO> Handle(GetAllSubMedalsQuery request, CancellationToken cancellationToken)
        {
            #region Filter
            var filterConditions = new Dictionary<Expression<Func<SubMedal, bool>>, bool>();

            if (!string.IsNullOrEmpty(request.Search))
            {
                filterConditions.Add(x => x.Medal.Name == request.Search || x.Medal.Name.Contains(request.Search) ||
                x.Medal.Category.Name == request.Search || x.Medal.Category.Name.Contains(request.Search)
                                          , true);
            }
            filterConditions.Add(x => x.Owner == _LoggedInUserId, true);
            #endregion
            var subMedalsDto = await _unitOfWork
                .Repository<SubMedal>()
                .GetAllAsNoTracking(x => x.State == State.NotDeleted)
                 .OrderBy(x => x.LastDate)

                .ApplyFilters(filterConditions, request.PageNumber, request.PageSize, ref _responseDTO)

                .Select(x => new GetAllSubMedalsDto
                {
                    MedalId = x.MedalId,
                    SubMedalId = x.Id,
                    LastDate = x.LastDate,
                    Name = x.Medal.Name,
                    CategoryName = x.Medal.Category.Name,
                    NumberMedal = x.Number,
                    NumberGivenMedal = x.avalible_For == Avalible_for.user ? x.Users.Where(o => o.medal == true).Count() :
                                   x.Orgs.Where(o => o.Medal == true).Count(),
                    sateMedal = x.LastDate >= DateTime.Now ? SateMedal.Inpprogress : SateMedal.Finsh,

                }).ToListAsync(cancellationToken);



            return _responseHelper.RetrievedSuccessfully(subMedalsDto, _stringLocalizer[SharedResourceKeys.SubMedalsRetrievedSuccessfully], ref _responseDTO);

        }
    }
}
