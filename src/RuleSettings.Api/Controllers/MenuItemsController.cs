using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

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

    /// <summary>Gets the active menu items.</summary>
    /// <returns>The active menu items.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet]
    public async Task<List<MenuItemResponse>> Get() => await _service.GetAsync();

    // Active menu items of a module (replaces the legacy raw-SQL "special query").
    /// <summary>Gets the active menu items for a module.</summary>
    /// <param name="moduleId">The module identifier.</param>
    /// <returns>The active menu items in the module.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("special")]
    public async Task<List<MenuItemResponse>> GetSpecial([FromQuery] int moduleId) => await _service.GetSpecialAsync(moduleId);

    /// <summary>Gets the modules available for menu-item assignment.</summary>
    /// <returns>The available modules.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("modules")]
    public async Task<List<ModuleResponse>> GetModules() => await _service.GetModulesAsync();

    /// <summary>Creates a menu item.</summary>
    /// <param name="request">The menu-item values.</param>
    /// <returns>The HTTP result indicating creation.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<IActionResult> Create(MenuItemRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>Updates a menu item.</summary>
    /// <param name="id">The menu-item identifier.</param>
    /// <param name="request">The updated menu-item values.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MenuItemRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>Deletes a menu item.</summary>
    /// <param name="id">The menu-item identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
