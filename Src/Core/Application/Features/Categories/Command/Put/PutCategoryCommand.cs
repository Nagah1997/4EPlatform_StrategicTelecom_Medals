using _4EPlatform.Application.Features.Categories.Command.DTOs;

namespace _4EPlatform.Application.Features.Categories.Command.Put
{
    public class PutCategoryCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public PutCategoryDTO DTO { get; set; }

    }
}
