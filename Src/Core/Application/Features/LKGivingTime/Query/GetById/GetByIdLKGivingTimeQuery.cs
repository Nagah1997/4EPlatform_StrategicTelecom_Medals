namespace _4EPlatform.Application.Features.LKNotification.Query.GetById
{
    public class GetByIdLKGivingTimeQuery : IRequest<ResponseDTO>
    {
        public Guid Id { get; set; }
        public GetByIdLKGivingTimeQuery(Guid id)
        {
            Id = id;
        }

    }
}
