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

    /// <summary>Gets menu assignments for a role.</summary>
    /// <param name="roleId">The role identifier.</param>
    /// <returns>The menu assignments for the role.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("by-role/{roleId:int}")]
    public async Task<List<MenuRoleResponse>> GetByRole(int roleId) => await _service.GetByRoleAsync(roleId);

    /// <summary>Gets role assignments for a menu item.</summary>
    /// <param name="menuItemId">The menu-item identifier.</param>
    /// <returns>The role assignments for the menu item.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("by-menu/{menuItemId:int}")]
    public async Task<List<MenuRoleResponse>> GetByMenu(int menuItemId) => await _service.GetByMenuItemAsync(menuItemId);

    /// <summary>Gets the roles available for menu assignment.</summary>
    /// <returns>The available roles.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("roles")]
    public async Task<List<RoleResponse>> GetRoles() => await _service.GetRolesAsync();

    // Replaces all menu items assigned to the role.
    /// <summary>Replaces the menu assignments for a role.</summary>
    /// <param name="request">The role and menu-item assignments.</param>
    /// <returns>The HTTP result indicating creation of the replacement.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<IActionResult> Save(MenuRoleRequest request)
    {
        await _service.SaveAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>Deletes all menu assignments for a role.</summary>
    /// <param name="roleId">The role identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("by-role/{roleId:int}")]
    public async Task<IActionResult> DeleteByRole(int roleId)
    {
        await _service.DeleteByRoleAsync(roleId);
        return NoContent();
    }
}
