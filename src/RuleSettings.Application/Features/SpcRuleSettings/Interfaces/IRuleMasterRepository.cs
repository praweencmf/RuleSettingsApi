namespace RuleSettings.Application.Features.SpcRuleSettings.Interfaces;

public interface IRuleMasterRepository
{
    Task<List<RuleMaster>> GetAllAsync();
    Task<RuleMaster?> GetByIdAsync(int id);
    Task<List<RuleMaster>> GetByNameAsync(string name);
    Task<int> AddAsync(RuleMaster ruleMaster);
    Task UpdateAsync(RuleMaster ruleMaster);
    Task DeleteAsync(int id, string deleteBy);
}
