using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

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
