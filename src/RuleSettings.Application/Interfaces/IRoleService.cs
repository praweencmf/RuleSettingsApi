namespace RuleSettings.Application.Interfaces;

public interface IRoleService
{
    Task<List<RoleResponse>> GetAsync(string? name);
    Task CreateAsync(RoleRequest request);
    Task UpdateAsync(int id, RoleRequest request);
    Task DeleteAsync(int id);
}
