namespace RuleSettings.Application.Features.SpcRuleSettings.Interfaces;

public interface ISpcRuleService
{
    Task<List<SpcRuleResponse>> GetAllAsync();
    Task<FacilityProdLevelResponse> GetFacilitiesAsync();
    Task<List<ProductResponse>> GetProductsAsync(string facility, string prodLevel, int masterId);
    Task<SpcRuleResponse> CreateAsync(SpcRuleRequest request);
    Task<SpcRuleResponse> UpdateAsync(int id, SpcRuleRequest request);
    Task DeleteAsync(int id);
}
