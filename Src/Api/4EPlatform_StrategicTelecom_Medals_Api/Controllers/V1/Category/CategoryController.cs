


namespace _4EPlatform_StrategicTelecom_Medals_Api.Controllers.V1.Category
{
    public class CategoryController : BaseController
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("PostCategory")]
        public async Task<ResponseDTO> PostCategory([FromForm] PostCategoryDTO DTO) => await _mediator.Send(new PostCategoryCommand { DTO = DTO });


        [HttpPut("PutCategory/{id}")]
        public async Task<ResponseDTO> PutCategory(Guid id, [FromForm] PutCategoryDTO DTO) => await _mediator.Send(new PutCategoryCommand { DTO = DTO, Id = id });


        [HttpDelete("DeleteCategory/{id}")]
        public async Task<ResponseDTO> DeleteCategory(Guid id) => await _mediator.Send(new DeleteCategoryCommand { Id = id });

        [HttpGet("GetAllCategory")]
        public async Task<ResponseDTO> GetAllCategory([FromQuery] GetAllCategoryQuery Command) => await _mediator.Send(Command);

        [HttpGet("GetCategoryById")]
        public async Task<ResponseDTO> GetCategoryById([FromQuery] GetCategoryByIdQuery Command) => await _mediator.Send(Command);

    }
}
