namespace _4EPlatform.Application.Features.Categories.Command.DTOs
{
    public record PostCategoryDTO
    {


        [PreventInjectionHTML]
        [PreventInjectionCSV]
        [PreventInjectionScript]

        public string Name { get; init; }

    }
}



