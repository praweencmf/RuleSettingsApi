using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RuleSettings.Application.Common;
using RuleSettings.Application.Dtos;
using RuleSettings.Application.Services;

namespace RuleSettings.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request) => await _auth.LoginAsync(request);

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<MeResponse>> Me() => await _auth.GetMeAsync();
}

[ApiController]
[Authorize(Policy = MenuKeys.Modules)]
[Route("api/modules")]
public class ModulesController : ControllerBase
{
    private readonly IModuleService _service;

    public ModulesController(IModuleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<List<ModuleResponse>> Get([FromQuery] string? name) => await _service.GetAsync(name);

    [HttpPost]
    public async Task<IActionResult> Create(ModuleRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ModuleRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.MenuItems)]
[Route("api/menu-items")]
public class MenuItemsController : ControllerBase
{
    private readonly IMenuItemService _service;

    public MenuItemsController(IMenuItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<List<MenuItemResponse>> Get() => await _service.GetAsync();

    // Active menu items of a module (replaces the legacy raw-SQL "special query").
    [HttpGet("special")]
    public async Task<List<MenuItemResponse>> GetSpecial([FromQuery] int moduleId) => await _service.GetSpecialAsync(moduleId);

    [HttpGet("modules")]
    public async Task<List<ModuleResponse>> GetModules() => await _service.GetModulesAsync();

    [HttpPost]
    public async Task<IActionResult> Create(MenuItemRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MenuItemRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.Roles)]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _service;

    public RolesController(IRoleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<List<RoleResponse>> Get([FromQuery] string? name) => await _service.GetAsync(name);

    [HttpPost]
    public async Task<IActionResult> Create(RoleRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RoleRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.UserGroupRole)]
[Route("api/user-group-roles")]
public class UserGroupRolesController : ControllerBase
{
    private readonly IUserGroupRoleService _service;

    public UserGroupRolesController(IUserGroupRoleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<List<UserGroupRoleResponse>> Get([FromQuery] string? name) => await _service.GetAsync(name);

    [HttpPost]
    public async Task<IActionResult> Create(UserGroupRoleRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UserGroupRoleRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.MenuRole)]
[Route("api/menu-roles")]
public class MenuRolesController : ControllerBase
{
    private readonly IMenuRoleService _service;

    public MenuRolesController(IMenuRoleService service)
    {
        _service = service;
    }

    [HttpGet("by-role/{roleId:int}")]
    public async Task<List<MenuRoleResponse>> GetByRole(int roleId) => await _service.GetByRoleAsync(roleId);

    [HttpGet("by-menu/{menuItemId:int}")]
    public async Task<List<MenuRoleResponse>> GetByMenu(int menuItemId) => await _service.GetByMenuItemAsync(menuItemId);

    [HttpGet("roles")]
    public async Task<List<RoleResponse>> GetRoles() => await _service.GetRolesAsync();

    // Replaces all menu items assigned to the role.
    [HttpPost]
    public async Task<IActionResult> Save(MenuRoleRequest request)
    {
        await _service.SaveAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpDelete("by-role/{roleId:int}")]
    public async Task<IActionResult> DeleteByRole(int roleId)
    {
        await _service.DeleteByRoleAsync(roleId);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.UserGroupMenuRole)]
[Route("api/user-group-menu-roles")]
public class UserGroupMenuRolesController : ControllerBase
{
    private readonly IUserGroupMenuRoleService _service;

    public UserGroupMenuRolesController(IUserGroupMenuRoleService service)
    {
        _service = service;
    }

    [HttpGet("by-role/{roleId:int}")]
    public async Task<List<UserGroupMenuRoleResponse>> GetByRole(int roleId) => await _service.GetByRoleAsync(roleId);

    [HttpGet("by-user/{userGroupId:int}")]
    public async Task<List<UserGroupMenuRoleResponse>> GetByUserGroup(int userGroupId) =>
        await _service.GetByUserGroupAsync(userGroupId);

    [HttpGet("roles")]
    public async Task<List<RoleResponse>> GetRoles() => await _service.GetRolesAsync();

    [HttpGet("user-groups")]
    public async Task<List<UserGroupRoleResponse>> GetUserGroups() => await _service.GetUserGroupsAsync();

    // Replaces all roles assigned to the user group.
    [HttpPost]
    public async Task<IActionResult> Save(UserGroupMenuRoleRequest request)
    {
        await _service.SaveAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpDelete("by-user/{userGroupId:int}")]
    public async Task<IActionResult> DeleteByUserGroup(int userGroupId)
    {
        await _service.DeleteByUserGroupAsync(userGroupId);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.SpcRuleSettings)]
[Route("api/spc-rules")]
public class SpcRulesController : ControllerBase
{
    private readonly ISpcRuleService _service;

    public SpcRulesController(ISpcRuleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<List<SpcRuleResponse>> Get() => await _service.GetAllAsync();

    [HttpGet("facilities")]
    public async Task<FacilityProdLevelResponse> GetFacilities() => await _service.GetFacilitiesAsync();

    [HttpGet("products")]
    public async Task<List<ProductResponse>> GetProducts(
        [FromQuery] string facility, [FromQuery] string prodLevel, [FromQuery] int masterId = 0) =>
        await _service.GetProductsAsync(facility, prodLevel, masterId);

    [HttpPost]
    public async Task<ActionResult<SpcRuleResponse>> Create(SpcRuleRequest request)
    {
        var created = await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id:int}")]
    public async Task<SpcRuleResponse> Update(int id, SpcRuleRequest request) => await _service.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}

[ApiController]
[Authorize(Policy = MenuKeys.SpcRuleSettings)]
[Route("api/spc-rules/lookups")]
public class SpcLookupsController : ControllerBase
{
    private readonly ISpcLookupService _service;

    public SpcLookupsController(ISpcLookupService service)
    {
        _service = service;
    }

    [HttpGet("rule-types")]
    public async Task<List<RuleTypeResponse>> GetRuleTypes() => await _service.GetRuleTypesAsync();

    [HttpGet("rule-parameters")]
    public async Task<List<RuleParameterResponse>> GetRuleParameters([FromQuery] string? name) =>
        await _service.GetRuleParametersAsync(name);

    [HttpGet("rule-masters")]
    public async Task<List<RuleMasterResponse>> GetRuleMasters([FromQuery] string? name) =>
        await _service.GetRuleMastersAsync(name);

    [HttpGet("rule-groups")]
    public async Task<List<RuleGroupResponse>> GetRuleGroups([FromQuery] int? masterId) =>
        await _service.GetRuleGroupsAsync(masterId);

    [HttpGet("rule-definitions")]
    public async Task<List<RuleDefinitionResponse>> GetRuleDefinitions([FromQuery] int? groupId, [FromQuery] int? parameterId) =>
        await _service.GetRuleDefinitionsAsync(groupId, parameterId);
}
