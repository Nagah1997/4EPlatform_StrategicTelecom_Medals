using _4EPlatform.Application.Features.Medals.Command.Put;

namespace _4EPlatform.Application.Features.Medals.Command.Dtos
{
    public record MedalDto
    {
        [PreventInjectionHTML]
        [PreventInjectionCSV]
        [PreventInjectionScript]
        public string Name { get; init; }
        public int Year { get; init; }
        public Giving_time giving_Time { get; init; }
        public string Description { get; init; }
        public string? imagename { get; init; }

        [PreventInjectionScriptFileAttribute]
        public IFormFile? ImagePath { get; init; }
        public Notification? notification { get; init; }
        public string? Message { get; init; }
        public bool IsDraft { get; init; }
        public List<PutSubMedalDto>? SubMedals { get; init; }
        public Guid CategoryId { get; init; }
        public Guid? Lk_MedalTypeId { get; init; }

    }
}
