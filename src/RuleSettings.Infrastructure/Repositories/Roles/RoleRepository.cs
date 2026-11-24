namespace RuleSettings.Infrastructure.Repositories.Roles;

public class RoleRepository : IRoleRepository
{
    private readonly IOracleExecutor _db;

    public RoleRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<Role>> GetAllAsync() => _db.QueryAsync("pkg_roles.sp_roles_get", Map);

    public async Task<Role?> GetByIdAsync(int id) =>
        (await _db.QueryAsync("pkg_roles.sp_roles_get_by_id", Map, ("id_i", id))).FirstOrDefault();

    public Task<List<Role>> GetByNameAsync(string name) =>
        _db.QueryAsync("pkg_roles.sp_roles_get_by_name", Map, ("name_i", name));

    public Task AddAsync(Role role) =>
        _db.ExecuteAsync("pkg_roles.sp_roles_add", ("name_i", role.Name), ("description_i", role.Description), ("createBy_i", role.CreateBy));

    public Task UpdateAsync(Role role) =>
        _db.ExecuteAsync("pkg_roles.sp_roles_edit", ("id_i", role.Id), ("name_i", role.Name),
            ("description_i", role.Description), ("updateBy_i", role.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("pkg_roles.sp_roles_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static Role Map(DbRow row) => row.Audit(new Role
    {
        Id = row.Get<int>("Id"),
        Name = row.Get<string>("Name") ?? string.Empty,
        Description = row.Get<string>("Description")
    });
}
