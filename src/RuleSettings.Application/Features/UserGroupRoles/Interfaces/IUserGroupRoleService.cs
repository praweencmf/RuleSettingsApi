namespace RuleSettings.Application.Features.UserGroupRoles.Interfaces;

public interface IUserGroupRoleService
{
    Task<List<UserGroupRoleResponse>> GetAsync(string? name);
    Task CreateAsync(UserGroupRoleRequest request);
    Task UpdateAsync(int id, UserGroupRoleRequest request);
    Task DeleteAsync(int id);
}
