namespace Domain.Models.Medals
{
    public class Category : AuditEntity<Guid>
    {
        public string Name { get; set; }

    }
}
