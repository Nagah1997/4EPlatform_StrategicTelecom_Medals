using _4EPlatform.Domain.Models.lookup;

namespace Domain.Models.Medals
{
    public class Medal : AuditEntity<Guid>
    {
        public string Name { get; set; }
        public int Year { get; set; }

        public Giving_time giving_Time { get; set; }
        public string Description { get; set; }
        public string? imagename { get; set; }
        public string? Imagepath { get; set; }


        public Notification? notification { get; set; }

        public string? Message { get; set; }
        public bool IsDraft { get; set; }
        public virtual ICollection<SubMedal> SubMedals { get; set; } = new HashSet<SubMedal>();
        public Guid? CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public Guid? LK_MedalTypeId { get; set; }
        public virtual LK_MedalType? LK_MedalType { get; set; }
    }
}
