using _4EPlatform.Application.Features.LKGivingTime.Validation;

namespace _4EPlatform.Application.Features.LKGivingTime.Command.Post
{
    public class PostLK_GivingTimeCommandHandler : IRequestHandler<PostLK_GivingTimeCommand, ResponseDTO>
    {
        private readonly IResponseHelper _responseHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PostLK_GivingTimeCommandHandler(IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _stringLocalizer = stringLocalizer;
            _responseHelper = responseHelper;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDTO> Handle(PostLK_GivingTimeCommand request, CancellationToken cancellationToken)
        {
            var validator = new PostLK_GivingTimeValidator(_unitOfWork, _stringLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return _responseHelper.FailedToSave(string.Join("-", validation.Errors.Select(n => n.ErrorMessage).ToList()));



            var LK_GivingTimeMap = _mapper.Map<LK_Giving_time>(request.DTO);
            await _unitOfWork.Repository<LK_Giving_time>().AddAsync(LK_GivingTimeMap);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.AddedSuccessfully]);
        }
    }

}

