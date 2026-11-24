using System.Reflection;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Dtos;
using RuleSettings.Application.Repositories;

namespace RuleSettings.Application.Services;

public class AuthService : IAuthService
{
    private const string AppName = "RuleSettingsApp";

    private readonly IAuthRepository _auth;
    private readonly IUserGroupRoleRepository _userGroups;
    private readonly IUserGroupMenuRoleRepository _userGroupMenuRoles;
    private readonly IRoleRepository _roles;
    private readonly IMenuRoleRepository _menuRoles;
    private readonly IMenuItemRepository _menuItems;
    private readonly IModuleRepository _modules;
    private readonly IJwtTokenService _jwt;
    private readonly ICurrentUser _user;

    public AuthService(
        IAuthRepository auth, IUserGroupRoleRepository userGroups, IUserGroupMenuRoleRepository userGroupMenuRoles,
        IRoleRepository roles, IMenuRoleRepository menuRoles, IMenuItemRepository menuItems, IModuleRepository modules,
        IJwtTokenService jwt, ICurrentUser user)
    {
        _auth = auth;
        _userGroups = userGroups;
        _userGroupMenuRoles = userGroupMenuRoles;
        _roles = roles;
        _menuRoles = menuRoles;
        _menuItems = menuItems;
        _modules = modules;
        _jwt = jwt;
        _user = user;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var appVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0.0";
        await _auth.ValidateLoginAsync(request.UserId, request.Password, Environment.MachineName.ToUpperInvariant(), AppName, appVersion);

        var logins = await _auth.GetUserGroupsAsync(request.UserId);
        var userId = logins.FirstOrDefault()?.UserId ?? request.UserId;

        var groups = new List<string>();
        var roleIds = new HashSet<int>();
        foreach (var login in logins)
        {
            groups.Add(login.GroupName);
            var group = (await _userGroups.GetByNameAsync(login.GroupName)).FirstOrDefault();
            if (group is null)
            {
                continue;
            }

            roleIds.UnionWith((await _userGroupMenuRoles.GetByUserGroupIdAsync(group.Id)).Select(r => r.RoleId));
        }

        var roleNames = (await _roles.GetAllAsync()).Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).Distinct().ToList();

        var menuItemIds = new HashSet<int>();
        foreach (var roleId in roleIds)
        {
            menuItemIds.UnionWith((await _menuRoles.GetByRoleIdAsync(roleId)).Select(m => m.MenuItemId));
        }

        var menuKeys = (await _menuItems.GetAllAsync())
            .Where(m => menuItemIds.Contains(m.Id) && m.PageKey.Length > 0)
            .Select(m => m.PageKey)
            .Distinct()
            .ToList();

        var token = _jwt.CreateToken(new TokenRequest(userId, groups.Distinct().ToList(), roleNames, menuKeys));
        return new LoginResponse
        {
            Token = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            UserId = userId,
            Groups = groups.Distinct().ToList(),
            Roles = roleNames,
            Menus = menuKeys
        };
    }

    public async Task<MeResponse> GetMeAsync()
    {
        var allowed = _user.MenuKeys.ToHashSet(StringComparer.Ordinal);
        var moduleNames = (await _modules.GetAllAsync()).ToDictionary(m => m.Id, m => m.Name);
        var menus = (await _menuItems.GetAllAsync())
            .Where(m => allowed.Contains(m.PageKey))
            .OrderBy(m => m.ModuleId)
            .ThenBy(m => m.SequenceNumber)
            .Select(m => new MenuNavResponse
            {
                Key = m.PageKey,
                Name = m.Name,
                PageUrl = m.PageUrl,
                SequenceNumber = m.SequenceNumber,
                ModuleId = m.ModuleId,
                ModuleName = moduleNames.GetValueOrDefault(m.ModuleId)
            })
            .ToList();

        return new MeResponse
        {
            UserId = _user.UserId,
            Groups = _user.Groups.ToList(),
            Roles = _user.Roles.ToList(),
            Menus = menus
        };
    }
}
