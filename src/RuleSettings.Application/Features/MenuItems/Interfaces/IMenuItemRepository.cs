namespace RuleSettings.Application.Features.MenuItems.Interfaces;

public interface IMenuItemRepository
{
    Task<List<MenuItem>> GetAllAsync();
    Task<MenuItem?> GetByIdAsync(int id);
    Task<List<MenuItem>> GetByNameAsync(string name);
    Task<List<MenuItem>> GetActiveByModuleIdAsync(int moduleId);
    Task AddAsync(MenuItem menuItem);
    Task UpdateAsync(MenuItem menuItem);
    Task DeleteAsync(int id, string deleteBy);
}
