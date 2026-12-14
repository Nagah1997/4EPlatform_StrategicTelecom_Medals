
namespace _4EPlatform.Application.Features.Categories.Query.GetAll
{
    public record GetAllCategoryQuery : IRequest<ResponseDTO>
    {

        public int PageNumber { get; init; }
        public int PageSize { get; init; }

        [PreventInjectionHTML]
        [PreventInjectionCSV]
        [PreventInjectionScript]
        public string? Search { get; init; }

    }
}
