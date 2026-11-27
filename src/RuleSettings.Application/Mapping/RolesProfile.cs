using AutoMapper;

namespace RuleSettings.Application.Mapping;

public class RolesProfile : Profile
{
    public RolesProfile()
    {
        CreateMap<Role, RoleResponse>();
        CreateMap<RoleRequest, Role>().IgnoreEntityFields();
    }
}
