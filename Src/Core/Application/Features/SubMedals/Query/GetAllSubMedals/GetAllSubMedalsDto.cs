namespace _4EPlatform.Application.Features.SubMedals.Query.GetAllSubMedals
{
    public class GetAllSubMedalsDto
    {
        public Guid MedalId { get; set; }
        public Guid SubMedalId { get; set; }

        public string Name { get; set; }

        public DateTime LastDate { get; set; }
        public int NumberMedal { get; set; }

        public SateMedal sateMedal { get; set; }

        public int NumberGivenMedal { get; set; }

        public int NumberRemainingMedal => NumberMedal - NumberGivenMedal;

        public string? CategoryName { get; set; }    




    }
}
