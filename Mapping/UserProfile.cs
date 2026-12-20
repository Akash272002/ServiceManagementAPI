using AutoMapper;
using ServiceManagementAPI.DTOs.User;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Mapping
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
            CreateMap<UserRequestDTO, User>().ForMember(
                dest=>dest.Role,opt=>opt.Ignore()).ForMember(
                dest=>dest.RoleId,opt=>opt.Ignore());
            CreateMap<UserUpdateRequestDTO, User>().ForMember(
              dest => dest.Role, opt => opt.Ignore()).ForMember(
              dest => dest.RoleId, opt => opt.Ignore()).ForMember(
                dest => dest.PasswordHash,opt=>opt.Ignore());
            CreateMap<User, UserResponseDTO>().ForMember(
                dest=>dest.Role,
                opt=>opt.MapFrom(src=>src.Role.Name));
        }
    }
}
