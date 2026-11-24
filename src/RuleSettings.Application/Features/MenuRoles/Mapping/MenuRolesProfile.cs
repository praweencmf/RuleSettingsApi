using AutoMapper;

namespace RuleSettings.Application.Features.MenuRoles.Mapping;

public class MenuRolesProfile : Profile
{
    public MenuRolesProfile()
    {
        CreateMap<MenuRole, MenuRoleResponse>()
            .ForMember(d => d.MenuItemName, o => o.Ignore())
            .ForMember(d => d.PageUrl, o => o.Ignore());
    }
}
