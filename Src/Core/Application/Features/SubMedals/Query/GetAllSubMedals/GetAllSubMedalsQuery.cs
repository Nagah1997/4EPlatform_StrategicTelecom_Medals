namespace _4EPlatform.Application.Features.SubMedals.Query.GetAllSubMedals
{
    public record GetAllSubMedalsQuery : IRequest<ResponseDTO>

    {

        [PreventInjectionHTML]
        [PreventInjectionCSV]
        [PreventInjectionScript]
        public string? Search { get; init; }
        public int PageNumber { get; init; }

        public int PageSize { get; init; }

    }



}
