using _4EPlatform.Application.Features.LkMedalType.Command.DTO;

namespace _4EPlatform.Application.Features.LkMedalType.Command.Post
{
    public class PostLK_MedalTypeCommand : IRequest<ResponseDTO>
    {
        public LK_MedalTypeDTO DTO { get; set; }
        public PostLK_MedalTypeCommand(LK_MedalTypeDTO dto)
        {
            DTO = dto;
        }


    }
}
