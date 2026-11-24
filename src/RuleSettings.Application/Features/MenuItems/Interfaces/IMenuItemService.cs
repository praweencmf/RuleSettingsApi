namespace RuleSettings.Application.Features.MenuItems.Interfaces;

public interface IMenuItemService
{
    Task<List<MenuItemResponse>> GetAsync();
    Task<List<MenuItemResponse>> GetSpecialAsync(int moduleId);
    Task<List<ModuleResponse>> GetModulesAsync();
    Task CreateAsync(MenuItemRequest request);
    Task UpdateAsync(int id, MenuItemRequest request);
    Task DeleteAsync(int id);
}
