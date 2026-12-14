namespace Domain.Models.Medals
{
    public class SubMedal : AuditEntity<Guid>
    {
        public DateTime LastDate { get; set; }
        public Guid Owner { get; set; }
        public int Number { get; set; }
        public Avalible_for avalible_For { get; set; }
        public virtual ICollection<Org> Orgs { get; set; } = new HashSet<Org>();
        public virtual ICollection<User> Users { get; set; } = new HashSet<User>();
        public Guid MedalId { get; set; }
        public virtual Medal Medal { get; set; }

    }
}
