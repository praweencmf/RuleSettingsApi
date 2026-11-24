using AutoMapper;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Dtos;
using RuleSettings.Application.Repositories;
using RuleSettings.Domain.Entities;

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

public class UserGroupMenuRoleService : IUserGroupMenuRoleService
{
    private readonly IUserGroupMenuRoleRepository _userGroupMenuRoles;
    private readonly IUserGroupRoleRepository _userGroups;
    private readonly IRoleRepository _roles;
    private readonly IMenuRoleRepository _menuRoles;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public UserGroupMenuRoleService(
        IUserGroupMenuRoleRepository userGroupMenuRoles, IUserGroupRoleRepository userGroups, IRoleRepository roles,
        IMenuRoleRepository menuRoles, IUnitOfWork unitOfWork, IMapper mapper, ICurrentUser user)
    {
        _userGroupMenuRoles = userGroupMenuRoles;
        _userGroups = userGroups;
        _roles = roles;
        _menuRoles = menuRoles;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<UserGroupMenuRoleResponse>> GetByRoleAsync(int roleId) =>
        await ToResponsesAsync(await _userGroupMenuRoles.GetByRoleIdAsync(roleId));

    public async Task<List<UserGroupMenuRoleResponse>> GetByUserGroupAsync(int userGroupId) =>
        await ToResponsesAsync(await _userGroupMenuRoles.GetByUserGroupIdAsync(userGroupId));

    // Only roles that already have menu items assigned can be given to a user group.
    public async Task<List<RoleResponse>> GetRolesAsync()
    {
        var roles = new List<Role>();
        foreach (var role in await _roles.GetAllAsync())
        {
            if ((await _menuRoles.GetByRoleIdAsync(role.Id)).Count > 0)
            {
                roles.Add(role);
            }
        }

        return _mapper.Map<List<RoleResponse>>(roles);
    }

    public async Task<List<UserGroupRoleResponse>> GetUserGroupsAsync() =>
        _mapper.Map<List<UserGroupRoleResponse>>((await _userGroups.GetAllAsync()).Where(g => !g.IsDeleted));

    // Replaces all roles of the user group (same as the legacy delete-then-add flow), atomically.
    public async Task SaveAsync(UserGroupMenuRoleRequest request)
    {
        ServiceGuards.EnsureFound(await _userGroups.GetByIdAsync(request.UserGroupId), nameof(UserGroupRole), request.UserGroupId);
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _userGroupMenuRoles.DeleteByUserGroupIdAsync(request.UserGroupId, _user.UserId);
            foreach (var roleId in request.RoleIds.Where(i => i != 0).Distinct())
            {
                await _userGroupMenuRoles.AddAsync(
                    new UserGroupMenuRole { UserGroupId = request.UserGroupId, RoleId = roleId, CreateBy = _user.UserId });
            }
        });
    }

    public Task DeleteByUserGroupAsync(int userGroupId) =>
        _userGroupMenuRoles.DeleteByUserGroupIdAsync(userGroupId, _user.UserId);

    private async Task<List<UserGroupMenuRoleResponse>> ToResponsesAsync(List<UserGroupMenuRole> items)
    {
        var roleNames = (await _roles.GetAllAsync()).ToDictionary(r => r.Id, r => r.Name);
        var responses = _mapper.Map<List<UserGroupMenuRoleResponse>>(items);
        responses.ForEach(r => r.RoleName = roleNames.GetValueOrDefault(r.RoleId));
        return responses;
    }
}
