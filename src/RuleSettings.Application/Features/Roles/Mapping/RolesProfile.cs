using AutoMapper;

namespace RuleSettings.Application.Features.Roles.Mapping;

public class RolesProfile : Profile
{
    public RolesProfile()
    {
        CreateMap<Role, RoleResponse>();
        CreateMap<RoleRequest, Role>().IgnoreEntityFields();
    }
}
