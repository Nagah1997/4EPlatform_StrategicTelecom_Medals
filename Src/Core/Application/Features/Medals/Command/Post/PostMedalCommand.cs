namespace _4EPlatform.Application.Features.Medals.Command.Post
{
    public class PostMedalCommand : IRequest<ResponseDTO>
    {
        public MedalDto MedalDto { get; set; }
    }
}
