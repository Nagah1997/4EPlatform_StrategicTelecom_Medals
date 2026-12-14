namespace _4EPlatform.Application.Features.Categories.Command.Delete
{
    public class DeleteCategoryCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
    }
}
