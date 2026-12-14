namespace _4EPlatform.Application.Features.LkMedalType.Query.DTO
{
    public record GetLKMedakTypeDTO
    {
        public Guid Id { get; init; }
        public required string NameAr { get; init; }
        public required string NameEn { get; init; }
        public bool IsSeed { get; init; }
    }
}
