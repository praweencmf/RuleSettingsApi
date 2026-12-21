using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Controllers;

[ApiController]
[Authorize(Policy = MenuKeys.SpcRuleSettings)]
[Route("api/spc-rules/lookups")]
public class SpcLookupsController : ControllerBase
{
    private readonly ISpcLookupService _service;

    public SpcLookupsController(ISpcLookupService service)
    {
        _service = service;
    }

    /// <summary>Gets the available SPC rule types.</summary>
    /// <returns>The SPC rule types.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("rule-types")]
    public async Task<List<RuleTypeResponse>> GetRuleTypes() => await _service.GetRuleTypesAsync();

    /// <summary>Gets SPC rule parameters, optionally filtered by name.</summary>
    /// <param name="name">An optional parameter name filter.</param>
    /// <returns>The matching rule parameters.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("rule-parameters")]
    public async Task<List<RuleParameterResponse>> GetRuleParameters([FromQuery] string? name) =>
        await _service.GetRuleParametersAsync(name);

    /// <summary>Gets SPC rule masters, optionally filtered by name.</summary>
    /// <param name="name">An optional master name filter.</param>
    /// <returns>The matching rule masters.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("rule-masters")]
    public async Task<List<RuleMasterResponse>> GetRuleMasters([FromQuery] string? name) =>
        await _service.GetRuleMastersAsync(name);

    /// <summary>Gets SPC rule groups, optionally filtered by master.</summary>
    /// <param name="masterId">An optional rule-master identifier.</param>
    /// <returns>The matching rule groups.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("rule-groups")]
    public async Task<List<RuleGroupResponse>> GetRuleGroups([FromQuery] int? masterId) =>
        await _service.GetRuleGroupsAsync(masterId);

    /// <summary>Gets SPC rule definitions, optionally filtered by group and parameter.</summary>
    /// <param name="groupId">An optional rule-group identifier.</param>
    /// <param name="parameterId">An optional rule-parameter identifier.</param>
    /// <returns>The matching rule definitions.</returns>
    /// <author>Praween Kumar</author>
    [HttpGet("rule-definitions")]
    public async Task<List<RuleDefinitionResponse>> GetRuleDefinitions([FromQuery] int? groupId, [FromQuery] int? parameterId) =>
        await _service.GetRuleDefinitionsAsync(groupId, parameterId);
}
