namespace RuleSettings.Application.Features.MenuRoles.Interfaces;

public interface IMenuRoleService
{
    Task<List<MenuRoleResponse>> GetByRoleAsync(int roleId);
    Task<List<MenuRoleResponse>> GetByMenuItemAsync(int menuItemId);
    Task<List<RoleResponse>> GetRolesAsync();
    Task SaveAsync(MenuRoleRequest request);
    Task DeleteByRoleAsync(int roleId);
}
