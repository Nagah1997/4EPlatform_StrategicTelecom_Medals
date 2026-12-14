namespace _4EPlatform.Application.Features.LkMedalType.Query.GetById
{
    public record GetByIdLKMedalTypeQuery : IRequest<ResponseDTO>
    {
        public Guid Id { get; init; }
        public GetByIdLKMedalTypeQuery(Guid id)
        {
            Id = id;
        }

    }
}


