
namespace _4EPlatform_StrategicTelecom_Medals_Api.Controllers.V1.SubMedals
{
    public class SubMedalsController : BaseController
    {
        private readonly IMediator _mediator;

        public SubMedalsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetSubMedalById")]
        public async Task<ResponseDTO> GetSubMedalById([FromQuery] GetSubMedalByIdQuery Command) => await _mediator.Send(Command);

        [HttpGet("GetAllSubMedals")]
        public async Task<ResponseDTO> GetAllSubMedals(int PageNumber, int PageSize, string? Search)
    => await _mediator.Send(new GetAllSubMedalsQuery { PageNumber = PageNumber, PageSize = PageSize, Search = Search });

    }
}
