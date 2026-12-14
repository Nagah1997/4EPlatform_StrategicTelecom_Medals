using _4EPlatform.Application.Features.LkMedalType.Command.DTO;


namespace _4EPlatform.Application.Mapping
{
    public partial class MappingProfile
    {
        public void LK_MedalTypeMapping()
        {
            CreateMap<LK_MedalTypeDTO, LK_MedalType>();
            CreateMap<LK_MedalType, LK_MedalTypeDTO>();
        }
    }
}

