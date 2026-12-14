using _4EPlatform.Application.Features.LkMedalType.Validation;

namespace _4EPlatform.Application.Features.LkMedalType.Command.Post
{
    public class PostLK_MedalTypeCommandHandler : IRequestHandler<PostLK_MedalTypeCommand, ResponseDTO>
    {
        private readonly IResponseHelper _responseHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PostLK_MedalTypeCommandHandler(IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _stringLocalizer = stringLocalizer;
            _responseHelper = responseHelper;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDTO> Handle(PostLK_MedalTypeCommand request, CancellationToken cancellationToken)
        {
            var validator = new PostLK_MedalTypeValidator(_unitOfWork, _stringLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return _responseHelper.FailedToSave(string.Join("-", validation.Errors.Select(n => n.ErrorMessage).ToList()));



            var LK_MedalTypeMap = _mapper.Map<LK_MedalType>(request.DTO);
            await _unitOfWork.Repository<LK_MedalType>().AddAsync(LK_MedalTypeMap);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.AddedSuccessfully]);
        }
    }

}

