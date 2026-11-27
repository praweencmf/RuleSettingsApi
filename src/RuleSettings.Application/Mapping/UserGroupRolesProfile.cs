using AutoMapper;

namespace RuleSettings.Application.Mapping;

public class UserGroupRolesProfile : Profile
{
    public UserGroupRolesProfile()
    {
        CreateMap<UserGroupRole, UserGroupRoleResponse>();
        CreateMap<UserGroupRoleRequest, UserGroupRole>().IgnoreEntityFields();
    }
}
