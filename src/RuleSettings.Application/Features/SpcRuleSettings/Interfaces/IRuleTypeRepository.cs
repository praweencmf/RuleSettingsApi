namespace RuleSettings.Application.Features.SpcRuleSettings.Interfaces;

public interface IRuleTypeRepository
{
    Task<List<RuleType>> GetAllAsync();
}
