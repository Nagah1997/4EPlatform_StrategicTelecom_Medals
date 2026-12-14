namespace _4EPlatform.Application.Features.LKNotification.Query.DTO
{
    public class GetLKGivingTimeDTO
    {
        public Guid Id { get; set; }
        public required string NameAr { get; set; }
        public required string NameEn { get; set; }
        public bool IsSeed { get; set; }
    }
}
