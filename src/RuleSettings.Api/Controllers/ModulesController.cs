using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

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

    /// <summary>Gets modules, optionally filtered by name.</summary>
    /// <param name="name">An optional module name filter.</param>
    /// <returns>The matching modules.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet]
    public async Task<List<ModuleResponse>> Get([FromQuery] string? name) => await _service.GetAsync(name);

    /// <summary>Creates a module.</summary>
    /// <param name="request">The module values.</param>
    /// <returns>The HTTP result indicating creation.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<IActionResult> Create(ModuleRequest request)
    {
        await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>Updates a module.</summary>
    /// <param name="id">The module identifier.</param>
    /// <param name="request">The updated module values.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ModuleRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>Deletes a module.</summary>
    /// <param name="id">The module identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
