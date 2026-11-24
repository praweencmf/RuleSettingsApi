using AutoMapper;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Common;
using RuleSettings.Application.Dtos;
using RuleSettings.Application.Exceptions;
using RuleSettings.Application.Repositories;
using RuleSettings.Domain.Entities;

namespace RuleSettings.Application.Services;

internal static class ServiceGuards
{
    // A name is a duplicate when any record other than the one being saved already uses it.
    public static void EnsureUnique(IEnumerable<Entity> sameName, int id, string message)
    {
        if (sameName.Any(e => e.Id != id))
        {
            throw new DuplicateException(message);
        }
    }

    public static T EnsureFound<T>(T? entity, string name, int id) where T : class =>
        entity ?? throw new NotFoundException(name, id);
}

public class ModuleService : IModuleService
{
    private readonly IModuleRepository _modules;
    private readonly IMenuItemRepository _menuItems;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public ModuleService(IModuleRepository modules, IMenuItemRepository menuItems, IMapper mapper, ICurrentUser user)
    {
        _modules = modules;
        _menuItems = menuItems;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<ModuleResponse>> GetAsync(string? name)
    {
        var modules = string.IsNullOrWhiteSpace(name) ? await _modules.GetAllAsync() : await _modules.GetByNameAsync(name);
        return _mapper.Map<List<ModuleResponse>>(modules);
    }

    public async Task CreateAsync(ModuleRequest request)
    {
        ServiceGuards.EnsureUnique(await _modules.GetByNameAsync(request.Name), 0, Messages.ModuleNameExists);
        var module = _mapper.Map<Module>(request);
        module.CreateBy = _user.UserId;
        await _modules.AddAsync(module);
    }

    public async Task UpdateAsync(int id, ModuleRequest request)
    {
        ServiceGuards.EnsureFound(await _modules.GetByIdAsync(id), nameof(Module), id);
        ServiceGuards.EnsureUnique(await _modules.GetByNameAsync(request.Name), id, Messages.ModuleNameExists);
        var module = _mapper.Map<Module>(request);
        module.Id = id;
        module.UpdateBy = _user.UserId;
        await _modules.UpdateAsync(module);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _modules.GetByIdAsync(id), nameof(Module), id);
        if ((await _menuItems.GetActiveByModuleIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.ModuleDelete);
        }

        await _modules.DeleteAsync(id, _user.UserId);
    }
}

public class MenuItemService : IMenuItemService
{
    private readonly IMenuItemRepository _menuItems;
    private readonly IModuleRepository _modules;
    private readonly IMenuRoleRepository _menuRoles;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public MenuItemService(
        IMenuItemRepository menuItems, IModuleRepository modules, IMenuRoleRepository menuRoles, IMapper mapper, ICurrentUser user)
    {
        _menuItems = menuItems;
        _modules = modules;
        _menuRoles = menuRoles;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<MenuItemResponse>> GetAsync() => await ToResponsesAsync(await _menuItems.GetAllAsync());

    public async Task<List<MenuItemResponse>> GetSpecialAsync(int moduleId) =>
        await ToResponsesAsync(await _menuItems.GetActiveByModuleIdAsync(moduleId));

    public async Task<List<ModuleResponse>> GetModulesAsync() =>
        _mapper.Map<List<ModuleResponse>>((await _modules.GetAllAsync()).Where(m => !m.IsDeleted));

    public async Task CreateAsync(MenuItemRequest request)
    {
        ServiceGuards.EnsureUnique(await _menuItems.GetByNameAsync(request.Name), 0, Messages.MenuItemNameExists);
        var menuItem = _mapper.Map<MenuItem>(request);
        menuItem.CreateBy = _user.UserId;
        await _menuItems.AddAsync(menuItem);
    }

    public async Task UpdateAsync(int id, MenuItemRequest request)
    {
        ServiceGuards.EnsureFound(await _menuItems.GetByIdAsync(id), nameof(MenuItem), id);
        ServiceGuards.EnsureUnique(await _menuItems.GetByNameAsync(request.Name), id, Messages.MenuItemNameExists);
        var menuItem = _mapper.Map<MenuItem>(request);
        menuItem.Id = id;
        menuItem.UpdateBy = _user.UserId;
        await _menuItems.UpdateAsync(menuItem);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _menuItems.GetByIdAsync(id), nameof(MenuItem), id);
        if ((await _menuRoles.GetByMenuItemIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.MenuItemDelete);
        }

        await _menuItems.DeleteAsync(id, _user.UserId);
    }

    private async Task<List<MenuItemResponse>> ToResponsesAsync(List<MenuItem> menuItems)
    {
        var moduleNames = (await _modules.GetAllAsync()).ToDictionary(m => m.Id, m => m.Name);
        var responses = _mapper.Map<List<MenuItemResponse>>(menuItems);
        responses.ForEach(r => r.ModuleName = moduleNames.GetValueOrDefault(r.ModuleId));
        return responses;
    }
}

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roles;
    private readonly IMenuRoleRepository _menuRoles;
    private readonly IUserGroupMenuRoleRepository _userGroupMenuRoles;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public RoleService(
        IRoleRepository roles, IMenuRoleRepository menuRoles, IUserGroupMenuRoleRepository userGroupMenuRoles,
        IMapper mapper, ICurrentUser user)
    {
        _roles = roles;
        _menuRoles = menuRoles;
        _userGroupMenuRoles = userGroupMenuRoles;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<RoleResponse>> GetAsync(string? name)
    {
        var roles = string.IsNullOrWhiteSpace(name) ? await _roles.GetAllAsync() : await _roles.GetByNameAsync(name);
        return _mapper.Map<List<RoleResponse>>(roles.Where(r => !r.IsDeleted));
    }

    public async Task CreateAsync(RoleRequest request)
    {
        ServiceGuards.EnsureUnique(await _roles.GetByNameAsync(request.Name), 0, Messages.RoleNameExists);
        var role = _mapper.Map<Role>(request);
        role.CreateBy = _user.UserId;
        await _roles.AddAsync(role);
    }

    public async Task UpdateAsync(int id, RoleRequest request)
    {
        ServiceGuards.EnsureFound(await _roles.GetByIdAsync(id), nameof(Role), id);
        ServiceGuards.EnsureUnique(await _roles.GetByNameAsync(request.Name), id, Messages.RoleNameExists);
        var role = _mapper.Map<Role>(request);
        role.Id = id;
        role.UpdateBy = _user.UserId;
        await _roles.UpdateAsync(role);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _roles.GetByIdAsync(id), nameof(Role), id);
        if ((await _menuRoles.GetByRoleIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.RoleMenuDelete);
        }

        if ((await _userGroupMenuRoles.GetByRoleIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.RoleUserDelete);
        }

        await _roles.DeleteAsync(id, _user.UserId);
    }
}

public class UserGroupRoleService : IUserGroupRoleService
{
    private readonly IUserGroupRoleRepository _userGroups;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public UserGroupRoleService(IUserGroupRoleRepository userGroups, IMapper mapper, ICurrentUser user)
    {
        _userGroups = userGroups;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<UserGroupRoleResponse>> GetAsync(string? name)
    {
        var groups = string.IsNullOrWhiteSpace(name) ? await _userGroups.GetAllAsync() : await _userGroups.GetByNameAsync(name);
        return _mapper.Map<List<UserGroupRoleResponse>>(groups.Where(g => !g.IsDeleted));
    }

    public async Task CreateAsync(UserGroupRoleRequest request)
    {
        ServiceGuards.EnsureUnique(await _userGroups.GetByNameAsync(request.Name), 0, Messages.UserGroupNameExists);
        var group = _mapper.Map<UserGroupRole>(request);
        group.CreateBy = _user.UserId;
        await _userGroups.AddAsync(group);
    }

    public async Task UpdateAsync(int id, UserGroupRoleRequest request)
    {
        ServiceGuards.EnsureFound(await _userGroups.GetByIdAsync(id), nameof(UserGroupRole), id);
        ServiceGuards.EnsureUnique(await _userGroups.GetByNameAsync(request.Name), id, Messages.UserGroupNameExists);
        var group = _mapper.Map<UserGroupRole>(request);
        group.Id = id;
        group.UpdateBy = _user.UserId;
        await _userGroups.UpdateAsync(group);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _userGroups.GetByIdAsync(id), nameof(UserGroupRole), id);
        await _userGroups.DeleteAsync(id, _user.UserId);
    }
}
