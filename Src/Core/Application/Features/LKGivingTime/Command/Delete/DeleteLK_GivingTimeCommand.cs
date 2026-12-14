namespace _4EPlatform.Application.Features.LKGivingTime.Command.Delete
{
    public class DeleteLK_GivingTimeCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public DeleteLK_GivingTimeCommand(Guid id)
        {
            Id = id;
        }

    }
}
