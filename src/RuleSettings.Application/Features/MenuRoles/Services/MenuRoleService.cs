using AutoMapper;

namespace RuleSettings.Application.Features.MenuRoles.Services;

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

    // Replaces all menu items of the role (same as the legacy delete-then-add flow), atomically.
    public async Task SaveAsync(MenuRoleRequest request)
    {
        ServiceGuards.EnsureFound(await _roles.GetByIdAsync(request.RoleId), nameof(Role), request.RoleId);
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _menuRoles.DeleteByRoleIdAsync(request.RoleId, _user.UserId);
            foreach (var menuItemId in request.MenuItemIds.Where(i => i != 0).Distinct())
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
