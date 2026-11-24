namespace RuleSettings.Application.Features.MenuRoles.Interfaces;

public interface IMenuRoleRepository
{
    Task<List<MenuRole>> GetByRoleIdAsync(int roleId);
    Task<List<MenuRole>> GetByMenuItemIdAsync(int menuItemId);
    Task AddAsync(MenuRole menuRole);
    Task DeleteByRoleIdAsync(int roleId, string deleteBy);
}
