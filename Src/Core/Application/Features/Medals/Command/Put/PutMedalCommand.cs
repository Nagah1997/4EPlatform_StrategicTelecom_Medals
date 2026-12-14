namespace _4EPlatform.Application.Features.Medals.Command.Put
{
    public class PutMedalCommand : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public MedalDto MedalDto { get; set; }
    }
}
