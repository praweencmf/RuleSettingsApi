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

    /// <summary>Gets all SPC rules.</summary>
    /// <returns>The SPC rules.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet]
    public async Task<List<SpcRuleResponse>> Get() => await _service.GetAllAsync();

    /// <summary>Gets the facilities and product levels available for SPC rules.</summary>
    /// <returns>The facility and product-level lookup values.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("facilities")]
    public async Task<FacilityProdLevelResponse> GetFacilities() => await _service.GetFacilitiesAsync();

    /// <summary>Gets products for the specified facility and product level.</summary>
    /// <param name="facility">The facility code.</param>
    /// <param name="prodLevel">The product level.</param>
    /// <param name="masterId">The optional rule-master identifier.</param>
    /// <returns>The matching products.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("products")]
    public async Task<List<ProductResponse>> GetProducts(
        [FromQuery] string facility, [FromQuery] string prodLevel, [FromQuery] int masterId = 0) =>
        await _service.GetProductsAsync(facility, prodLevel, masterId);

    /// <summary>Creates an SPC rule.</summary>
    /// <param name="request">The SPC rule values.</param>
    /// <returns>The created SPC rule.</returns>
    /// <author>Praween Kumar</author>
    [HttpPost]
    public async Task<ActionResult<SpcRuleResponse>> Create(SpcRuleRequest request)
    {
        var created = await _service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>Updates an SPC rule.</summary>
    /// <param name="id">The SPC rule identifier.</param>
    /// <param name="request">The updated SPC rule values.</param>
    /// <returns>The updated SPC rule.</returns>
    /// <author>Praween Kumar</author>
    [HttpPut("{id:int}")]
    public async Task<SpcRuleResponse> Update(int id, SpcRuleRequest request) => await _service.UpdateAsync(id, request);

    /// <summary>Deletes an SPC rule.</summary>
    /// <param name="id">The SPC rule identifier.</param>
    /// <returns>The HTTP result indicating completion.</returns>
    /// <author>Praween Kumar</author>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
