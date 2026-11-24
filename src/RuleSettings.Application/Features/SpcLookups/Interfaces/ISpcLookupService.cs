namespace RuleSettings.Application.Features.SpcLookups.Interfaces;

public interface ISpcLookupService
{
    Task<List<RuleTypeResponse>> GetRuleTypesAsync();
    Task<List<RuleParameterResponse>> GetRuleParametersAsync(string? name);
    Task<List<RuleMasterResponse>> GetRuleMastersAsync(string? name);
    Task<List<RuleGroupResponse>> GetRuleGroupsAsync(int? masterId);
    Task<List<RuleDefinitionResponse>> GetRuleDefinitionsAsync(int? groupId, int? parameterId);
}
