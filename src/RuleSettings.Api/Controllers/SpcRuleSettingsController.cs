using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

[ApiController]
[Authorize(Policy = MenuKeys.SpcRuleSettings)]
[Route("api/spc-rules")]
public class SpcRuleSettingsController : ControllerBase
{
    private readonly ISpcRuleService _service;

    public SpcRuleSettingsController(ISpcRuleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<List<SpcRuleResponse>> Get() => await _service.GetAllAsync();

    [HttpGet("facilities")]
    public async Task<FacilityProdLevelResponse> GetFacilities() => await _service.GetFacilitiesAsync();

    [HttpGet("products")]
    public async Task<List<ProductResponse>> GetProducts(
        [FromQuery] string facility, [FromQuery] string prodLevel, [FromQuery] int masterId = 0) =>
        await _service.GetProductsAsync(facility, prodLevel, masterId);

    [HttpPost]
    public async Task<ActionResult<SpcRuleResponse>> Create(SpcRuleRequest request)
    {
        var created = await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id:int}")]
    public async Task<SpcRuleResponse> Update(int id, SpcRuleRequest request) => await _service.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
