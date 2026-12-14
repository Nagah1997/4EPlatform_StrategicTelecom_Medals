namespace Domain.Models.Medals
{
    public class Org : AuditEntity<Guid>
    {
        public Guid Orgid { get; set; }
        public bool Medal { get; set; }
        public Guid SubMedalId { get; set; }
        public virtual SubMedal SubMedal { get; set; }
    }
}
