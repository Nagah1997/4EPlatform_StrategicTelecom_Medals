namespace _4EPlatform.Application.Features.Delete.Command.Delete
{
    public class DeleteMedalCommand : IRequest<ResponseDTO>
    {
        public Guid MedalId { get; set; }
    }
}
