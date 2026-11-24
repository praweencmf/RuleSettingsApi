using AutoMapper;

namespace RuleSettings.Application.Features.MenuItems.Mapping;

public class MenuItemsProfile : Profile
{
    public MenuItemsProfile()
    {
        CreateMap<MenuItem, MenuItemResponse>().ForMember(d => d.ModuleName, o => o.Ignore());
        CreateMap<MenuItemRequest, MenuItem>().IgnoreEntityFields();
    }
}
