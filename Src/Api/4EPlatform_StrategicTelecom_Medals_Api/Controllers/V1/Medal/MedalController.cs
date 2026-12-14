

namespace _4EPlatform_StrategicTelecom_Medals_Api.Controllers.V1.Medal
{
    public class MedalController(IMediator mediator) : BaseController
    {

        [HttpPost("PostMedal")]
        public Task<ResponseDTO> PostMedal([FromForm] MedalDto DTO) => mediator.Send(new PostMedalCommand { MedalDto = DTO });

        [HttpPut("PutMedal/{id}")]
        public Task<ResponseDTO> PutMedal(Guid id, [FromForm] MedalDto DTO) => mediator.Send(new PutMedalCommand { MedalDto = DTO, Id = id });


        [HttpDelete("DeleteMedal/{id}")]
        public Task<ResponseDTO> DeleteMedal(Guid id) => mediator.Send(new DeleteMedalCommand { MedalId = id });


        [HttpPut("GiveMedals")]
        public Task<ResponseDTO> GiveMedals([FromForm] PutMedalStatusCommand command) => mediator.Send(command);





        [HttpGet("GetAllMedalByUserId")]
        public Task<ResponseDTO> GetAllMedalByUserId([FromQuery] GetAllMedalLoggedInUserQuery command) => mediator.Send(command);

        [HttpGet("GetMedalById")]
        public Task<ResponseDTO> GetMedalById([FromQuery] GetMedalByIdQuery command) => mediator.Send(command);

    }
}
