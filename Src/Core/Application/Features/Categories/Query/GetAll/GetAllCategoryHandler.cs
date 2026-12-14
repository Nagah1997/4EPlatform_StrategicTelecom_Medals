namespace _4EPlatform.Application.Features.Categories.Query.GetAll
{
    public class GetAllCategoryHandler : IRequestHandler<GetAllCategoryQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ResponseDTO _responseDTO;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IResponseHelper _responseHelper;

        public GetAllCategoryHandler(IUnitOfWork unitOfWork, IResponseHelper responseHelper, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _responseHelper = responseHelper;
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            _responseDTO = new ResponseDTO();
        }
        public async Task<ResponseDTO> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var categories = await _unitOfWork.Repository<Category>().GetAllAsNoTracking(x => x.State == State.NotDeleted && (string.IsNullOrEmpty(request.Search) ? true : x.Name.Contains(request.Search)), request.PageNumber, request.PageSize, ref _responseDTO).Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                }).ToListAsync(cancellationToken);
                if (!categories.Any())
                {
                    return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

                }
                return _responseHelper.RetrievedSuccessfully(categories, _stringLocalizer[SharedResourceKeys.RetrievedSuccessfully], ref _responseDTO);


            }
            catch
            {
                return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.FailedToSave]);
            }
        }
    }
}
