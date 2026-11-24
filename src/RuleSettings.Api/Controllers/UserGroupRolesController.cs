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
