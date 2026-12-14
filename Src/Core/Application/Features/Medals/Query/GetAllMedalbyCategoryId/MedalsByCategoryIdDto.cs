namespace _4EPlatform.Application.Features.Medals.Query.GetAllMedalByCategoryId
{
    public class MedalsByCategoryIdDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { set; get; }
        public bool IsDraft { get; set; }
        public Guid Owner { get; set; }
        public string? GivingTime { get; set; }
        public int TotalMedalsCount { get; set; }

    }
}
