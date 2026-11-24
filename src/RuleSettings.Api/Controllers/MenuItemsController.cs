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
