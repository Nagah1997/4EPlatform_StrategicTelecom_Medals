using Domain.Models.Medals;

namespace _4EPlatform.Domain.Models.lookup
{
    public class LK_MedalType : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<Medal> Medal { get; set; } = new HashSet<Medal>();
    }
}
