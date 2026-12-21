using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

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

    /// <summary>Gets user groups, optionally filtered by name.</summary>
    /// <param name="name">An optional user-group name filter.</param>
    /// <returns>The matching user groups.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet]
    public async Task<List<UserGroupRoleResponse>> Get([FromQuery] string? name) => await _service.GetAsync(name);

    /// <summary>Creates a user group.</summary>
    /// <param name="request">The user-group values.</param>
    /// <returns>The HTTP result indicating creation.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<IActionResult> Create(UserGroupRoleRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>Updates a user group.</summary>
    /// <param name="id">The user-group identifier.</param>
    /// <param name="request">The updated user-group values.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UserGroupRoleRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>Deletes a user group.</summary>
    /// <param name="id">The user-group identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
