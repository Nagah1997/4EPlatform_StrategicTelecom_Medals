namespace _4EPlatform.Application.Features.Medals.Command.Put
{
    public class PutMedalHandler : IRequestHandler<PutMedalCommand, ResponseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHelper _responseHelper;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _hosting;
        public readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PutMedalHandler(IUnitOfWork unitOfWork,
       IResponseHelper responseHelper, IMapper mapper, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _responseHelper = responseHelper;
            _mapper = mapper;
            _hosting = hosting;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<ResponseDTO> Handle(PutMedalCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var medal = _unitOfWork.Repository<Medal>()
                    .GetAllAsTracking(x => x.Id == request.Id)
                    .FirstOrDefault();

                if (medal == null)
                {
                    return _responseHelper.FailedToSave($"Medal with ID {request.Id} not found.");
                }
                //if (medal.IsDraft == false)
                //{
                //    return _responseHelper.FailedToSave(_stringLocalizer[SharedResourceKeys.MedalWithIDCanNotUpdateAsItIsPublish]);
                //}


                var validator = new PostMedalValidation(_unitOfWork, _stringLocalizer, request.Id);
                var validationResult = await validator.ValidateAsync(request.MedalDto);

                if (!validationResult.IsValid)
                {
                    //var errors = JsonSerializer.Serialize(validationResult.Errors.Select(e => e.ErrorMessage));
                    return _responseHelper.FailedToSave(string.Join("-", validationResult.Errors.Select(n => n.ErrorMessage).ToList()));
                    // return _responseHelper.FailedToSave(errors);
                }





                // --- Handle SubMedals ---
                var dtoSubMedals = request.MedalDto.SubMedals ?? new List<PutSubMedalDto>();

                // 1. Delete removed submedals
                var subMedalsToDelete = medal.SubMedals
                    .Where(sm => !dtoSubMedals.Any(dto => dto.Id == sm.Id))
                    .ToList();
                if (subMedalsToDelete.Any())
                {


                    foreach (var subMedal in subMedalsToDelete)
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

                // 2.Update existing submedals

                foreach (var subMedal in medal.SubMedals)
                {
                    var dto = dtoSubMedals.FirstOrDefault(x => x.Id == subMedal.Id);
                    if (dto != null)
                    {


                        _mapper.Map(dto, subMedal); // update fields
                        await _unitOfWork.Repository<SubMedal>().UpdateAsync(subMedal);
                    }
                }
                //   var imageName = medal.imagename;



                if (request.MedalDto.ImagePath != null)
                {
                    var mainImage = await Upload.UploadFiles(request.MedalDto.ImagePath, _hosting, medal.Id.ToString(), "MedalMainImage");
                    medal.Imagepath = mainImage;

                }

                // 3. Add new submedals
                var newSubMedals = dtoSubMedals
                .Where(dto => !medal.SubMedals.Any(sm => sm.Id == dto.Id))
                .ToList();
                if (newSubMedals.Any())
                {
                    foreach (var dto in newSubMedals)
                    {
                        var newSubMedal = _mapper.Map<SubMedal>(dto);
                        newSubMedal.MedalId = medal.Id;
                        await _unitOfWork.Repository<SubMedal>().AddAsync(newSubMedal);

                    }
                }
                _mapper.Map(request.MedalDto, medal);
                // Save changes
                await _unitOfWork.Repository<Medal>().UpdateAsync(medal);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return _responseHelper.SavedSuccessfully(medal.Id, _stringLocalizer[SharedResourceKeys.UpdateSuccessfully]);
            }
            catch (Exception ex)
            {
                return _responseHelper.FailedToSave($"An error occurred while updating the medal: {ex.Message}");
            }
        }

    }
}
