using AutoMapper;

namespace RuleSettings.Application.Features.UserGroupRoles.Mapping;

public class UserGroupRolesProfile : Profile
{
    public UserGroupRolesProfile()
    {
        CreateMap<UserGroupRole, UserGroupRoleResponse>();
        CreateMap<UserGroupRoleRequest, UserGroupRole>().IgnoreEntityFields();
    }
}
