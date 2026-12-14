namespace _4EPlatform.Application.Features.LkMedalType.Command.Delete
{
    public class DeleteLKMedalTypeCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public DeleteLKMedalTypeCommand(Guid id)
        {
            Id = id;
        }
    }
}
