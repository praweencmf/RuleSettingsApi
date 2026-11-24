using AutoMapper;

namespace RuleSettings.Application.Features.UserGroupMenuRoles.Mapping;

public class UserGroupMenuRolesProfile : Profile
{
    public UserGroupMenuRolesProfile()
    {
        CreateMap<UserGroupMenuRole, UserGroupMenuRoleResponse>().ForMember(d => d.RoleName, o => o.Ignore());
    }
}
