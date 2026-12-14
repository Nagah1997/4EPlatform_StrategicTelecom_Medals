
using _4EPlatform.Application.Features.LkMedalType.Command.DTO;
using _4EPlatform.Application.Features.LkMedalType.Command.Post;
using _4EPlatform.Application.Features.LkMedalType.Command.Put;

namespace _4EPlatform_StrategicTelecom_Medals_Api.Controllers.V1.Lookups
{
    public class LK_MedalTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public LK_MedalTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ResponseDTO> Get() => await _mediator.Send(new GetAlLKMedalTypeQuery());

        [HttpGet("{Id}")]


        public async Task<ResponseDTO> Get(Guid Id) => await _mediator.Send(new GetByIdLKMedalTypeQuery(Id));
        [HttpPost]
        public async Task<ResponseDTO> Post([FromForm] LK_MedalTypeDTO DTO) => await _mediator.Send(new PostLK_MedalTypeCommand(DTO));
        [HttpPut]
        public async Task<ResponseDTO> Put(Guid id, [FromForm] LK_MedalTypeDTO DTO) => await _mediator.Send(new PutLK_MedalTypeCommand(id, DTO));

        [HttpDelete("{id}")]
        public async Task<ResponseDTO> Delete(Guid id) => await _mediator.Send(new DeleteLKMedalTypeCommand(id));
    }
}
