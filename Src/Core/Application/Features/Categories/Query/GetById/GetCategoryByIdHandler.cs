

namespace _4EPlatform.Application.Features.Categories.Query.GetById
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        public ResponseDTO _responseDTO;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetCategoryByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _responseDTO = new ResponseDTO();
        }
        public async Task<ResponseDTO> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var categoryOld = await _unitOfWork.Repository<Category>().GetAllAsNoTracking(x => x.State == State.NotDeleted && x.Id == request.Id).Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                }).FirstOrDefaultAsync();
                if (categoryOld == null)
                {
                    return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

                }

                return _responseHelper.RetrievedSuccessfully(categoryOld, _stringLocalizer[SharedResourceKeys.CategoryRetrievedSuccessfully]);

            }
            catch
            {
                return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.FailedToSave]);
            }
        }
    }
}
