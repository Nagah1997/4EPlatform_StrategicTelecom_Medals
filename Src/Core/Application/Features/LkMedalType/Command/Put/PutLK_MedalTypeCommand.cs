using _4EPlatform.Application.Features.LkMedalType.Command.DTO;

namespace _4EPlatform.Application.Features.LkMedalType.Command.Put
{
    public class PutLK_MedalTypeCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public LK_MedalTypeDTO DTO { get; set; }
        public PutLK_MedalTypeCommand(Guid id, LK_MedalTypeDTO dto)
        {
            Id = id;
            DTO = dto;
        }

    }
}
