using RuleSettings.Application.Dtos;

namespace RuleSettings.Application.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<MeResponse> GetMeAsync();
}

public interface IModuleService
{
    Task<List<ModuleResponse>> GetAsync(string? name);
    Task CreateAsync(ModuleRequest request);
    Task UpdateAsync(int id, ModuleRequest request);
    Task DeleteAsync(int id);
}

public interface IMenuItemService
{
    Task<List<MenuItemResponse>> GetAsync();
    Task<List<MenuItemResponse>> GetSpecialAsync(int moduleId);
    Task<List<ModuleResponse>> GetModulesAsync();
    Task CreateAsync(MenuItemRequest request);
    Task UpdateAsync(int id, MenuItemRequest request);
    Task DeleteAsync(int id);
}

public interface IRoleService
{
    Task<List<RoleResponse>> GetAsync(string? name);
    Task CreateAsync(RoleRequest request);
    Task UpdateAsync(int id, RoleRequest request);
    Task DeleteAsync(int id);
}

public interface IUserGroupRoleService
{
    Task<List<UserGroupRoleResponse>> GetAsync(string? name);
    Task CreateAsync(UserGroupRoleRequest request);
    Task UpdateAsync(int id, UserGroupRoleRequest request);
    Task DeleteAsync(int id);
}

public interface IMenuRoleService
{
    Task<List<MenuRoleResponse>> GetByRoleAsync(int roleId);
    Task<List<MenuRoleResponse>> GetByMenuItemAsync(int menuItemId);
    Task<List<RoleResponse>> GetRolesAsync();
    Task SaveAsync(MenuRoleRequest request);
    Task DeleteByRoleAsync(int roleId);
}

public interface IUserGroupMenuRoleService
{
    Task<List<UserGroupMenuRoleResponse>> GetByRoleAsync(int roleId);
    Task<List<UserGroupMenuRoleResponse>> GetByUserGroupAsync(int userGroupId);
    Task<List<RoleResponse>> GetRolesAsync();
    Task<List<UserGroupRoleResponse>> GetUserGroupsAsync();
    Task SaveAsync(UserGroupMenuRoleRequest request);
    Task DeleteByUserGroupAsync(int userGroupId);
}

public interface ISpcRuleService
{
    Task<List<SpcRuleResponse>> GetAllAsync();
    Task<FacilityProdLevelResponse> GetFacilitiesAsync();
    Task<List<ProductResponse>> GetProductsAsync(string facility, string prodLevel, int masterId);
    Task<SpcRuleResponse> CreateAsync(SpcRuleRequest request);
    Task<SpcRuleResponse> UpdateAsync(int id, SpcRuleRequest request);
    Task DeleteAsync(int id);
}

public interface ISpcLookupService
{
    Task<List<RuleTypeResponse>> GetRuleTypesAsync();
    Task<List<RuleParameterResponse>> GetRuleParametersAsync(string? name);
    Task<List<RuleMasterResponse>> GetRuleMastersAsync(string? name);
    Task<List<RuleGroupResponse>> GetRuleGroupsAsync(int? masterId);
    Task<List<RuleDefinitionResponse>> GetRuleDefinitionsAsync(int? groupId, int? parameterId);
}
