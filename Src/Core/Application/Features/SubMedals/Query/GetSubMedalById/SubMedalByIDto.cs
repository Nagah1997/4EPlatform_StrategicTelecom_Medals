namespace _4EPlatform.Application.Features.SubMedals.Query.GetSubMedalById
{
    public class SubMedalByIDto
    {

        public DateTime LastDate { get; set; }

        public Avalible_for avalible_For { get; set; }

        public Guid UserOrOrgId { get; set; }
        public string UserOrOrgName { get; set; }
        public bool available { get; set; }


    }


}
