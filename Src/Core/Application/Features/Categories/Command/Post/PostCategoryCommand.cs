

namespace _4EPlatform.Application.Features.Categories.Command.Post
{
    public class PostCategoryCommand : IRequest<ResponseDTO>
    {
        public PostCategoryDTO DTO { get; set; }

    }
}
