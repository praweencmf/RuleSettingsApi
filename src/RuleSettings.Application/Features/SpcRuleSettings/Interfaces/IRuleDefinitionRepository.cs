namespace RuleSettings.Application.Features.SpcRuleSettings.Interfaces;

public interface IRuleDefinitionRepository
{
    Task<List<RuleDefinition>> GetAllAsync();
    Task<List<RuleDefinition>> GetByGroupIdAsync(int groupId);
    Task<List<RuleDefinition>> GetByParameterIdAsync(int parameterId);
    Task<int> AddAsync(RuleDefinition ruleDefinition);
    Task DeleteAsync(int id, string deleteBy);
}
