using RuleSettings.Domain.Entities;

namespace RuleSettings.Application.Repositories;

public interface IModuleRepository
{
    Task<List<Module>> GetAllAsync();
    Task<Module?> GetByIdAsync(int id);
    Task<List<Module>> GetByNameAsync(string name);
    Task AddAsync(Module module);
    Task UpdateAsync(Module module);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IMenuItemRepository
{
    Task<List<MenuItem>> GetAllAsync();
    Task<MenuItem?> GetByIdAsync(int id);
    Task<List<MenuItem>> GetByNameAsync(string name);
    Task<List<MenuItem>> GetActiveByModuleIdAsync(int moduleId);
    Task AddAsync(MenuItem menuItem);
    Task UpdateAsync(MenuItem menuItem);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync();
    Task<Role?> GetByIdAsync(int id);
    Task<List<Role>> GetByNameAsync(string name);
    Task AddAsync(Role role);
    Task UpdateAsync(Role role);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IUserGroupRoleRepository
{
    Task<List<UserGroupRole>> GetAllAsync();
    Task<UserGroupRole?> GetByIdAsync(int id);
    Task<List<UserGroupRole>> GetByNameAsync(string name);
    Task AddAsync(UserGroupRole userGroupRole);
    Task UpdateAsync(UserGroupRole userGroupRole);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IMenuRoleRepository
{
    Task<List<MenuRole>> GetByRoleIdAsync(int roleId);
    Task<List<MenuRole>> GetByMenuItemIdAsync(int menuItemId);
    Task AddAsync(MenuRole menuRole);
    Task DeleteByRoleIdAsync(int roleId, string deleteBy);
}

public interface IUserGroupMenuRoleRepository
{
    Task<List<UserGroupMenuRole>> GetByUserGroupIdAsync(int userGroupId);
    Task<List<UserGroupMenuRole>> GetByRoleIdAsync(int roleId);
    Task AddAsync(UserGroupMenuRole userGroupMenuRole);
    Task DeleteByUserGroupIdAsync(int userGroupId, string deleteBy);
}

public interface IRuleTypeRepository
{
    Task<List<RuleType>> GetAllAsync();
}

public interface IRuleParameterRepository
{
    Task<List<RuleParameter>> GetAllAsync();
    Task<List<RuleParameter>> GetByNameAsync(string name);
}

public interface IRuleMasterRepository
{
    Task<List<RuleMaster>> GetAllAsync();
    Task<RuleMaster?> GetByIdAsync(int id);
    Task<List<RuleMaster>> GetByNameAsync(string name);
    Task<int> AddAsync(RuleMaster ruleMaster);
    Task UpdateAsync(RuleMaster ruleMaster);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IRuleGroupRepository
{
    Task<List<RuleGroup>> GetAllAsync();
    Task<List<RuleGroup>> GetByMasterIdAsync(int masterId);
    Task<int> AddAsync(RuleGroup ruleGroup);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IRuleDefinitionRepository
{
    Task<List<RuleDefinition>> GetAllAsync();
    Task<List<RuleDefinition>> GetByGroupIdAsync(int groupId);
    Task<List<RuleDefinition>> GetByParameterIdAsync(int parameterId);
    Task<int> AddAsync(RuleDefinition ruleDefinition);
    Task DeleteAsync(int id, string deleteBy);
}

public interface IProtosDataRepository
{
    Task<List<ProtosData>> GetFacilityProdLevelsAsync();
    Task<List<ProtosData>> GetProductsAsync(string facility, string prodLevel);
}

public record UserGroupLogin(string UserId, string GroupName);

public interface IAuthRepository
{
    // Calls PKG_USER_LOG_IN.sp_validate_user_login; throws UnauthorizedException when rejected.
    Task ValidateLoginAsync(string userId, string password, string terminal, string appName, string appVersion);
    Task<List<UserGroupLogin>> GetUserGroupsAsync(string userId);
}
