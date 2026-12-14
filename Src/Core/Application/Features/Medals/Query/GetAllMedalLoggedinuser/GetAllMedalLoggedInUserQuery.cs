namespace _4EPlatform.Application.Features.Medals.Query.GetAllMedalLoggedInUserHandler
{
    public class GetAllMedalLoggedInUserQuery : IRequest<ResponseDTO>
    {
        public Guid UserId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
