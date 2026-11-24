namespace RuleSettings.Application.Features.Modules.Interfaces;

public interface IModuleRepository
{
    Task<List<Module>> GetAllAsync();
    Task<Module?> GetByIdAsync(int id);
    Task<List<Module>> GetByNameAsync(string name);
    Task AddAsync(Module module);
    Task UpdateAsync(Module module);
    Task DeleteAsync(int id, string deleteBy);
}
