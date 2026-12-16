using AutoMapper;
using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Services;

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

    /// <summary>Creates a menu item for an active module. Author: Praween Kumar.</summary>
    public async Task CreateAsync(MenuItemRequest request)
    {
        ServiceGuards.EnsureUnique(await _menuItems.GetByNameAsync(request.Name), 0, Messages.MenuItemNameExists);
        await EnsureActiveModuleAsync(request.ModuleId);
        var menuItem = _mapper.Map<MenuItem>(request);
        menuItem.CreateBy = _user.UserId;
        await _menuItems.AddAsync(menuItem);
    }

    /// <summary>Updates an existing menu item for an active module. Author: Praween Kumar.</summary>
    public async Task UpdateAsync(int id, MenuItemRequest request)
    {
        ServiceGuards.EnsureFound(await _menuItems.GetByIdAsync(id), nameof(MenuItem), id);
        ServiceGuards.EnsureUnique(await _menuItems.GetByNameAsync(request.Name), id, Messages.MenuItemNameExists);
        await EnsureActiveModuleAsync(request.ModuleId);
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

    /// <summary>Rejects missing or soft-deleted modules before a write. Author: Praween Kumar.</summary>
    private async Task EnsureActiveModuleAsync(int moduleId)
    {
        var module = await _modules.GetByIdAsync(moduleId);
        if (module is null || module.IsDeleted)
            throw new ValidationException($"Module '{moduleId}' was not found or is deleted.");
    }

    private async Task<List<MenuItemResponse>> ToResponsesAsync(List<MenuItem> menuItems)
    {
        var moduleNames = (await _modules.GetAllAsync()).ToDictionary(m => m.Id, m => m.Name);
        var responses = _mapper.Map<List<MenuItemResponse>>(menuItems);
        responses.ForEach(r => r.ModuleName = moduleNames.GetValueOrDefault(r.ModuleId));
        return responses;
    }
}
