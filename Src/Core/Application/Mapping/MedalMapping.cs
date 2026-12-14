using _4EPlatform.Application.Features.Medals.Command.Put;
using _4EPlatform.Application.Features.Medals.Query.GetAllMedalByCategoryId;

namespace _4EPlatform.Application.Mapping
{
    public partial class MappingProfile
    {
        public void MedalMapping()
        {
            #region Post And Put Mapping
            CreateMap<OrgMedalsDto, Org>();
            CreateMap<UserMedalsDto, User>();
            CreateMap<SubMedalDto, SubMedal>();
            CreateMap<PutSubMedalDto, SubMedal>();
            CreateMap<MedalDto, Medal>()
                .ForMember(dest => dest.Imagepath, opt => opt.Ignore());

            #endregion

            #region GetMedalsByCategoryIdDto
            CreateMap<Medal, MedalsByCategoryIdDto>()
                    .ForMember(des => des.Owner, opt => opt.MapFrom(src => src.SubMedals.Select(x => x.Owner).FirstOrDefault()))
                    .ForMember(des => des.TotalMedalsCount, opt => opt.MapFrom(src => src.SubMedals.Sum(subMedal => subMedal.Number)))
                      .ForMember(des => des.TotalMedalsCount, opt => opt.MapFrom(src => src.SubMedals.Sum(subMedal => subMedal.Number)))
                      .ForMember(des => des.GivingTime, opt => opt.MapFrom(src => src.giving_Time.ToString()));



            CreateMap<Medal, GetMedalByIdDto>()
                 .ForMember(des => des.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
              .ForMember(des => des.TotalMedalsCount, opt => opt.MapFrom(src => src.SubMedals.Sum(subMedal => subMedal.Number)))
              .ForMember(des => des.TotalRemandMedals, opt => opt.MapFrom(src => src.SubMedals.Sum(subMedal => subMedal.Number) - src.SubMedals.Sum(subMedal => subMedal.Users.Where(o => o.medal == true).Count() + subMedal.Orgs.Where(o => o.Medal == true).Count())));



            CreateMap<SubMedal, SubMedalByMedalIdDto>();
            CreateMap<Org, OrgDto>();
            CreateMap<User, UserDto>();

            #region Proto Mapping
            CreateMap<MedalsByCategoryIdDto, GetAllMedalbyCategoryIdProto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id.ToString() ?? ""))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? ""))
                 .ForMember(des => des.TotalMedalsCount, opt => opt.MapFrom(src => src.TotalMedalsCount));
            #endregion
            #endregion
        }
    }
}
