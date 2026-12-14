namespace Domain.Models.Medals
{
    public class User : AuditEntity<Guid>
    {
        public Guid Userid { get; set; }
        public bool medal { get; set; }
        public Guid SubMedalId { get; set; }
        public virtual SubMedal SubMedal { get; set; }
    }
}
