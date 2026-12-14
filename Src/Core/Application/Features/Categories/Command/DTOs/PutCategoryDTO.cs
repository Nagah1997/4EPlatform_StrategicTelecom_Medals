namespace _4EPlatform.Application.Features.Categories.Command.DTOs
{
    public record PutCategoryDTO
    {
        [PreventInjectionHTML]
        [PreventInjectionCSV]
        [PreventInjectionScript]
        public string Name { get; init; }
    }

}
