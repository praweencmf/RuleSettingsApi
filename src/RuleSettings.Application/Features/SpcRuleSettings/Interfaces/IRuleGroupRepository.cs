namespace RuleSettings.Application.Features.SpcRuleSettings.Interfaces;

public interface IRuleGroupRepository
{
    Task<List<RuleGroup>> GetAllAsync();
    Task<List<RuleGroup>> GetByMasterIdAsync(int masterId);
    Task<int> AddAsync(RuleGroup ruleGroup);
    Task DeleteAsync(int id, string deleteBy);
}
