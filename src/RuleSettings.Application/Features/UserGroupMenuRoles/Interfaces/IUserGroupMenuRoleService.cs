namespace RuleSettings.Application.Features.UserGroupMenuRoles.Interfaces;

public interface IUserGroupMenuRoleService
{
    Task<List<UserGroupMenuRoleResponse>> GetByRoleAsync(int roleId);
    Task<List<UserGroupMenuRoleResponse>> GetByUserGroupAsync(int userGroupId);
    Task<List<RoleResponse>> GetRolesAsync();
    Task<List<UserGroupRoleResponse>> GetUserGroupsAsync();
    Task SaveAsync(UserGroupMenuRoleRequest request);
    Task DeleteByUserGroupAsync(int userGroupId);
}
