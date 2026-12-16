using AutoMapper;
using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Services;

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

    /// <summary>Validates roles and atomically replaces a group's assignments. Author: Praween Kumar.</summary>
    public async Task SaveAsync(UserGroupMenuRoleRequest request)
    {
        var group = await _userGroups.GetByIdAsync(request.UserGroupId);
        ServiceGuards.EnsureFound(group is { IsDeleted: false } ? group : null, nameof(UserGroupRole), request.UserGroupId);
        var roleIds = request.RoleIds.Where(i => i != 0).Distinct().ToList();
        if (roleIds.Any(i => i < 0))
        {
            throw new ValidationException("Role IDs must reference active roles.");
        }

        if (roleIds.Count > 0)
        {
            var activeIds = (await _roles.GetAllAsync()).Where(r => !r.IsDeleted).Select(r => r.Id).ToHashSet();
            if (roleIds.Any(i => !activeIds.Contains(i)))
            {
                throw new ValidationException("Role IDs must reference active roles.");
            }
        }

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _userGroupMenuRoles.DeleteByUserGroupIdAsync(request.UserGroupId, _user.UserId);
            foreach (var roleId in roleIds)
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
