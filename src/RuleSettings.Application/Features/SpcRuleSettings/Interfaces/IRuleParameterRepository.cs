namespace RuleSettings.Application.Features.SpcRuleSettings.Interfaces;

public interface IRuleParameterRepository
{
    Task<List<RuleParameter>> GetAllAsync();
    Task<List<RuleParameter>> GetByNameAsync(string name);
}
