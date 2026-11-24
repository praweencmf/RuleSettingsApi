namespace RuleSettings.Application.Features.UserGroupRoles.Interfaces;

public interface IUserGroupRoleRepository
{
    Task<List<UserGroupRole>> GetAllAsync();
    Task<UserGroupRole?> GetByIdAsync(int id);
    Task<List<UserGroupRole>> GetByNameAsync(string name);
    Task AddAsync(UserGroupRole userGroupRole);
    Task UpdateAsync(UserGroupRole userGroupRole);
    Task DeleteAsync(int id, string deleteBy);
}
