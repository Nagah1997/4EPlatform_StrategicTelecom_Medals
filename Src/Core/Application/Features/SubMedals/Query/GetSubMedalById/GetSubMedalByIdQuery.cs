namespace _4EPlatform.Application.Features.SubMedals.Query.GetSubMedalById
{
    public record GetSubMedalByIdQuery(Guid SubMedalId, int PageNumber, int PageSize) : IRequest<ResponseDTO>;



}
