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

    [HttpGet("rule-types")]
    public async Task<List<RuleTypeResponse>> GetRuleTypes() => await _service.GetRuleTypesAsync();

    [HttpGet("rule-parameters")]
    public async Task<List<RuleParameterResponse>> GetRuleParameters([FromQuery] string? name) =>
        await _service.GetRuleParametersAsync(name);

    [HttpGet("rule-masters")]
    public async Task<List<RuleMasterResponse>> GetRuleMasters([FromQuery] string? name) =>
        await _service.GetRuleMastersAsync(name);

    [HttpGet("rule-groups")]
    public async Task<List<RuleGroupResponse>> GetRuleGroups([FromQuery] int? masterId) =>
        await _service.GetRuleGroupsAsync(masterId);

    [HttpGet("rule-definitions")]
    public async Task<List<RuleDefinitionResponse>> GetRuleDefinitions([FromQuery] int? groupId, [FromQuery] int? parameterId) =>
        await _service.GetRuleDefinitionsAsync(groupId, parameterId);
}
