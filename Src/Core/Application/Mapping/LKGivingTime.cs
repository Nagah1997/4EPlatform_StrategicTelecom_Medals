using _4EPlatform.Application.Features.LKGivingTime.Command.DTO;

namespace _4EPlatform.Application.Mapping
{
    public partial class MappingProfile
    {
        public void LK_GivingTimeMapping()
        {
            CreateMap<LK_GivingTimeDTO, LK_Giving_time>();
            CreateMap<LK_Giving_time, LK_GivingTimeDTO>();
        }
    }
}
