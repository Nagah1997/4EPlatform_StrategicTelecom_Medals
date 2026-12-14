namespace _4EPlatform.Application.Features.Medals.Command.Put
{
    public class PutSubMedalDto
    {
        public Guid Id { get; set; }
        public DateTime LastDate { get; set; } = DateTime.UtcNow;
        public Guid Owner { get; set; }
        public int Number { get; set; }

        public Avalible_for avalible_For { get; set; }
        public List<OrgMedalsDto>? Orgs { get; set; }
        public List<UserMedalsDto>? Users { get; set; }
    }
}
