using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using HomeBuddy.Domain.Entities;
using AutoMapper;

namespace HomeBuddy.Infrastructure.Configs
{
    public class MappingProfileConfiguration : Profile
    {
        public MappingProfileConfiguration()
        {
            CreateMap<User, AuthenticationResponse>(MemberList.None);
            CreateMap<User, UserResponse>(MemberList.None);
            CreateMap<BasicUser, BasicAuthResponse>(MemberList.None);
            CreateMap<AddUserRequest, User>(MemberList.None)
                .ForMember(dest => dest.DefaultRole, opt => opt.MapFrom(src => src.Role));
        }
    }
}
