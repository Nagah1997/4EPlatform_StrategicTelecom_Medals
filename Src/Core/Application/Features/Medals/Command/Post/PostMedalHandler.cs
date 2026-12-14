namespace _4EPlatform.Application.Features.Medals.Command.Post
{
    public class PostMedalHandler : IRequestHandler<PostMedalCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _hosting;
        public readonly IStringLocalizer<SharedResource> _stringLocalizer;




        public PostMedalHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer,
      IResponseHelper responseHelper, IMapper mapper, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _mapper = mapper;
            _hosting = hosting;
            _stringLocalizer = stringLocalizer;


        }

        public async Task<ResponseDTO> Handle(PostMedalCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var validator = new PostMedalValidation(_unitOfWork, _stringLocalizer, Guid.Empty);
                var validation = await validator.ValidateAsync(request.MedalDto);
                if (!validation.IsValid)
                {
                    var message = string.Join(" ", validation.Errors.Select(n => n.ErrorMessage).ToList());
                    return _responseHelper.FailedToSave(message);
                }


                var newMedal = _mapper.Map<Medal>(request.MedalDto);
                if (request.MedalDto.ImagePath != null)
                {
                    var mainImage = await Upload.UploadImage(request.MedalDto.ImagePath, _hosting, newMedal.imagename ?? " ");
                    newMedal.Imagepath = mainImage;
                }

                await _unitOfWork.Repository<Medal>().AddAsync(newMedal);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return _responseHelper.SavedSuccessfully(newMedal.Id, _stringLocalizer[SharedResourceKeys.AddedSuccessfully]);

            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave(ex.Message);
            }
        }
    }
}
