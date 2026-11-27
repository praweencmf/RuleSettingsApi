namespace RuleSettings.Application.Interfaces;

public interface IRuleTypeRepository
{
    Task<List<RuleType>> GetAllAsync();
}
