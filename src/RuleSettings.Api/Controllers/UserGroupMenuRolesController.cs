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

    /// <summary>Gets user-group assignments for a role.</summary>
    /// <param name="roleId">The role identifier.</param>
    /// <returns>The user-group assignments for the role.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("by-role/{roleId:int}")]
    public async Task<List<UserGroupMenuRoleResponse>> GetByRole(int roleId) => await _service.GetByRoleAsync(roleId);

    /// <summary>Gets role assignments for a user group.</summary>
    /// <param name="userGroupId">The user-group identifier.</param>
    /// <returns>The role assignments for the user group.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("by-user/{userGroupId:int}")]
    public async Task<List<UserGroupMenuRoleResponse>> GetByUserGroup(int userGroupId) =>
        await _service.GetByUserGroupAsync(userGroupId);

    /// <summary>Gets the roles available for user-group assignment.</summary>
    /// <returns>The available roles.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("roles")]
    public async Task<List<RoleResponse>> GetRoles() => await _service.GetRolesAsync();

    /// <summary>Gets the available user groups.</summary>
    /// <returns>The user groups.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("user-groups")]
    public async Task<List<UserGroupRoleResponse>> GetUserGroups() => await _service.GetUserGroupsAsync();

    // Replaces all roles assigned to the user group.
    /// <summary>Replaces the role assignments for a user group.</summary>
    /// <param name="request">The user group and role assignments.</param>
    /// <returns>The HTTP result indicating creation of the replacement.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<IActionResult> Save(UserGroupMenuRoleRequest request)
    {
        await _service.SaveAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>Deletes all role assignments for a user group.</summary>
    /// <param name="userGroupId">The user-group identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("by-user/{userGroupId:int}")]
    public async Task<IActionResult> DeleteByUserGroup(int userGroupId)
    {
        await _service.DeleteByUserGroupAsync(userGroupId);
        return NoContent();
    }
}
