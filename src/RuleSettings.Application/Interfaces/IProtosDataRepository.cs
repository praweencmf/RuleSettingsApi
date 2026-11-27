namespace RuleSettings.Application.Interfaces;

public interface IProtosDataRepository
{
    Task<List<ProtosData>> GetFacilityProdLevelsAsync();
    Task<List<ProtosData>> GetProductsAsync(string facility, string prodLevel);
}
