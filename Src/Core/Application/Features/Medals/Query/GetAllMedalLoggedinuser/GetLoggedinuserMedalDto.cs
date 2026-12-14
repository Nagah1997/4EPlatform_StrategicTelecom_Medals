namespace _4EPlatform.Application.Features.Medals.Query.GetAllMedalLoggedInUserHandler
{
    public class GetLoggedInuserMedalDto
    {
        public Guid SubMedalId { get; set; }
        public string Name { get; set; }
        public string? imagename { get; set; }
        public string? Imagepath { get; set; }
        public required string MedalTypeEn { get; set; }
        public required string MedalTypeAr { get; set; }



        public string? Username { get; set; }
        public Guid? UserId { get; set; }

        public DateTime? GivenDate { get; set; }

    }
}
