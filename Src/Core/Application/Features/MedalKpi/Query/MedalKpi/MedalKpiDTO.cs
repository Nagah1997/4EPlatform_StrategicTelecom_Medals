namespace _4EPlatform.Application.Features.MedalKpi.Query.MedalKpi
{
    public class MedalKpiDTO
    {
        public int MedalCategoryCount { get; set; }
        public List<medalCountsPerOrg>? medalCountsPerOrg { get; set; }
        public List<medalCategoryCounts>? medalCategoryCounts { get; set; }

        public int SubMedalCount { get; set; }
        public int MedalCount { get; set; }


    }


    public class medalCountsPerOrg
    {


        public Guid OrgId { get; set; }
        public int MedalCount { get; set; }
    }

    public class medalCategoryCounts
    {


        public Category Category { get; set; }
        public int MedalCount { get; set; }
    }
}
