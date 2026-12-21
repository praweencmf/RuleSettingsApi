using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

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

    /// <summary>Gets roles, optionally filtered by name.</summary>
    /// <param name="name">An optional role name filter.</param>
    /// <returns>The matching roles.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet]
    public async Task<List<RoleResponse>> Get([FromQuery] string? name) => await _service.GetAsync(name);

    /// <summary>Creates a role.</summary>
    /// <param name="request">The role values.</param>
    /// <returns>The HTTP result indicating creation.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<IActionResult> Create(RoleRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>Updates a role.</summary>
    /// <param name="id">The role identifier.</param>
    /// <param name="request">The updated role values.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RoleRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>Deletes a role.</summary>
    /// <param name="id">The role identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
