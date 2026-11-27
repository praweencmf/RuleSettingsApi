namespace RuleSettings.Application.Interfaces;

public interface IUserGroupMenuRoleRepository
{
    Task<List<UserGroupMenuRole>> GetByUserGroupIdAsync(int userGroupId);
    Task<List<UserGroupMenuRole>> GetByRoleIdAsync(int roleId);
    Task AddAsync(UserGroupMenuRole userGroupMenuRole);
    Task DeleteByUserGroupIdAsync(int userGroupId, string deleteBy);
}
