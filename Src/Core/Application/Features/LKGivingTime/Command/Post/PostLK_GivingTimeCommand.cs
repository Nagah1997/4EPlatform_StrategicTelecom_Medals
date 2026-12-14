using _4EPlatform.Application.Features.LKGivingTime.Command.DTO;

namespace _4EPlatform.Application.Features.LKGivingTime.Command.Post
{
    public class PostLK_GivingTimeCommand : IRequest<ResponseDTO>
    {
        public LK_GivingTimeDTO DTO { get; set; }
        public PostLK_GivingTimeCommand(LK_GivingTimeDTO dto)
        {
            DTO = dto;
        }


    }
}
