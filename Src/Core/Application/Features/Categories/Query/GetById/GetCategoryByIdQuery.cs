namespace _4EPlatform.Application.Features.Categories.Query.GetById
{
    public record GetCategoryByIdQuery(Guid Id) : IRequest<ResponseDTO>;

}
