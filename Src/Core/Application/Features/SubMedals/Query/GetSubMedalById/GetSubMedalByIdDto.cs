namespace _4EPlatform.Application.Features.SubMedals.Query.GetSubMedalById
{
    public class GetSubMedalByIdDto
    {
        public Guid MedalId { get; set; }
        public Guid SubMedalId { get; set; }

        public int Year { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public Giving_time giving_Time { get; set; }


        public List<SubMedalByIDto> subMedals { get; set; } = new List<SubMedalByIDto>();

        public int NumberMedal { get; set; }

        public int NumberGivenMedal { get; set; }

        public int NumberRemainingMedal => NumberMedal - NumberGivenMedal;

        public int PageIndex { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);

    }


}
