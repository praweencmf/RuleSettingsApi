using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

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
