namespace _4EPlatform.Application.Features.Medals.Command.PutMedalStatus
{
    public class PutMedalStatusCommand : IRequest<ResponseDTO>
    {
        public PutMedalStatusDTO DTO { get; set; } = new PutMedalStatusDTO();


    }
}
