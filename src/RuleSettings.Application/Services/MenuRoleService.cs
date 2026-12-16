using AutoMapper;
using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Services;

public class MenuRoleService : IMenuRoleService
{
    private readonly IMenuRoleRepository _menuRoles;
    private readonly IMenuItemRepository _menuItems;
    private readonly IRoleRepository _roles;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public MenuRoleService(
        IMenuRoleRepository menuRoles, IMenuItemRepository menuItems, IRoleRepository roles,
        IUnitOfWork unitOfWork, IMapper mapper, ICurrentUser user)
    {
        _menuRoles = menuRoles;
        _menuItems = menuItems;
        _roles = roles;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<MenuRoleResponse>> GetByRoleAsync(int roleId) =>
        await ToResponsesAsync(await _menuRoles.GetByRoleIdAsync(roleId));

    public async Task<List<MenuRoleResponse>> GetByMenuItemAsync(int menuItemId) =>
        await ToResponsesAsync(await _menuRoles.GetByMenuItemIdAsync(menuItemId));

    public async Task<List<RoleResponse>> GetRolesAsync() =>
        _mapper.Map<List<RoleResponse>>((await _roles.GetAllAsync()).Where(r => !r.IsDeleted));

    /// <summary>Validates menu items and atomically replaces a role's assignments. Author: Praween Kumar.</summary>
    public async Task SaveAsync(MenuRoleRequest request)
    {
        var role = await _roles.GetByIdAsync(request.RoleId);
        ServiceGuards.EnsureFound(role is { IsDeleted: false } ? role : null, nameof(Role), request.RoleId);
        var menuItemIds = request.MenuItemIds.Where(i => i != 0).Distinct().ToList();
        if (menuItemIds.Any(i => i < 0))
        {
            throw new ValidationException("Menu item IDs must reference active menu items.");
        }

        if (menuItemIds.Count > 0)
        {
            var activeIds = (await _menuItems.GetAllAsync()).Where(i => !i.IsDeleted).Select(i => i.Id).ToHashSet();
            if (menuItemIds.Any(i => !activeIds.Contains(i)))
            {
                throw new ValidationException("Menu item IDs must reference active menu items.");
            }
        }

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _menuRoles.DeleteByRoleIdAsync(request.RoleId, _user.UserId);
            foreach (var menuItemId in menuItemIds)
            {
                await _menuRoles.AddAsync(new MenuRole { RoleId = request.RoleId, MenuItemId = menuItemId, CreateBy = _user.UserId });
            }
        });
    }

    public Task DeleteByRoleAsync(int roleId) => _menuRoles.DeleteByRoleIdAsync(roleId, _user.UserId);

    private async Task<List<MenuRoleResponse>> ToResponsesAsync(List<MenuRole> menuRoles)
    {
        var menuItems = (await _menuItems.GetAllAsync()).ToDictionary(m => m.Id);
        var responses = _mapper.Map<List<MenuRoleResponse>>(menuRoles);
        foreach (var response in responses)
        {
            if (menuItems.TryGetValue(response.MenuItemId, out var menuItem))
            {
                response.MenuItemName = menuItem.Name;
                response.PageUrl = menuItem.PageUrl;
            }
        }

        return responses;
    }
}
