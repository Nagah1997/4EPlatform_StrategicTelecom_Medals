
namespace _4EPlatform_StrategicTelecom_Medals_Api.Controllers.V1.MedalKpiController
{

    public class MedalKpiController(IMediator mediator) : BaseController
    {

        [HttpGet("MedalCategoryCount")]
        public Task<ResponseDTO> MedalCategoryCount() => mediator.Send(new MedalCategoryCountQuery());
        [HttpGet("MedalCount")]
        public Task<ResponseDTO> MedalCount() => mediator.Send(new MedalCountQuery());
        [HttpGet("SubMedalCount")]
        public Task<ResponseDTO> SubMedalCount() => mediator.Send(new SubMedalCountQuery());
        [HttpGet("MedalOrgCount")]
        public Task<ResponseDTO> MedalOrgCount() => mediator.Send(new MedalOrgCountQuery());
        //[HttpGet]
        //public Task<ResponseDTO> Get() => mediator.Send(new MedalKpiQuery());



    }
}
