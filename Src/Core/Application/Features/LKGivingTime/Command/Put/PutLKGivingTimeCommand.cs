using _4EPlatform.Application.Features.LKGivingTime.Command.DTO;

namespace _4EPlatform.Application.Features.LKNotification.Command.Put
{
    public class PutLKGivingTimeCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public LK_GivingTimeDTO DTO { get; set; }
        public PutLKGivingTimeCommand(Guid id, LK_GivingTimeDTO dto)
        {
            Id = id;
            DTO = dto;
        }

    }
}
