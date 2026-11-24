namespace RuleSettings.Application.Features.Modules.Interfaces;

public interface IModuleService
{
    Task<List<ModuleResponse>> GetAsync(string? name);
    Task CreateAsync(ModuleRequest request);
    Task UpdateAsync(int id, ModuleRequest request);
    Task DeleteAsync(int id);
}
