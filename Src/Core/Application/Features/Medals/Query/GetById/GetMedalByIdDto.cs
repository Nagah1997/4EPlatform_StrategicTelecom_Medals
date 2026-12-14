namespace _4EPlatform.Application.Features.Medals.Query.GetById
{
    public class GetMedalByIdDto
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
        public List<SubMedalByMedalIdDto> SubMedals { get; set; } = new List<SubMedalByMedalIdDto>();
        public Guid CategoryId { get; set; }
        public Guid? LK_MedalTypeId { get; set; }
        public string? CategoryName { get; set; }
        public int TotalMedalsCount { get; set; }
        public int TotalRemandMedals { get; set; }


    }

    public class SubMedalByMedalIdDto
    {
        public Guid Id { get; set; }
        public DateTime LastDate { get; set; }
        public Guid Owner { get; set; }
        public string OwnerName { get; set; }

        public int Number { get; set; }
        public Avalible_for avalible_For { get; set; }
        public List<OrgDto> Orgs { get; set; } = new List<OrgDto>();
        public List<UserDto> Users { get; set; } = new List<UserDto>();

    }
    public class OrgDto
    {
        public Guid Orgid { get; set; }
        public bool Medal { get; set; }

        public string OrgNameEn { get; set; }
        public string OrgNameAr { get; set; }


    }
    public class UserDto
    {
        public Guid Userid { get; set; }
        public bool medal { get; set; }

        public string UserName { get; set; }
    }
}
