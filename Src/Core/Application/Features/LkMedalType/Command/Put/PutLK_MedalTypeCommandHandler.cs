using _4EPlatform.Application.Features.LkMedalType.Validation;

namespace _4EPlatform.Application.Features.LkMedalType.Command.Put
{
    public class PutLK_MedalTypeCommandHandler : IRequestHandler<PutLK_MedalTypeCommand, ResponseDTO>
    {
        private readonly IResponseHelper _responseHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PutLK_MedalTypeCommandHandler(IStringLocalizer<SharedResource> stringLocalizer, IResponseHelper responseHelper, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _stringLocalizer = stringLocalizer;
            _responseHelper = responseHelper;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDTO> Handle(PutLK_MedalTypeCommand request, CancellationToken cancellationToken)
        {
            var validator = new PutLK_MedalTypeValidator(_unitOfWork, _stringLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return _responseHelper.FailedToSave(string.Join("-", validation.Errors.Select(n => n.ErrorMessage).ToList()));

            var LK_MedalType = await _unitOfWork.Repository<LK_MedalType>().GetAllAsTracking(e => e.Id == request.Id).FirstOrDefaultAsync();
            if (LK_MedalType == null)
                return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.NotFound]);

            if (LK_MedalType.IsSeed)
                return _responseHelper.NotFound(_stringLocalizer[SharedResourceKeys.CanNotEditThisTypeAsItsSeeded]);
            var LK_MedalTypeMap = _mapper.Map(request.DTO, LK_MedalType);

            await _unitOfWork.Repository<LK_MedalType>().UpdateAsync(LK_MedalTypeMap);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return _responseHelper.SavedSuccessfully(_stringLocalizer[SharedResourceKeys.UpdateSuccessfully]);
        }
    }
}

