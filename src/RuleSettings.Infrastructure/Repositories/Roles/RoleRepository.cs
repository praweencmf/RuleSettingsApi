namespace RuleSettings.Infrastructure.Repositories.Roles;

public class RoleRepository : DbRepository, IRoleRepository
{
    public RoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<Role>> GetAllAsync() => ExecProcRetDataViewAsync("pkg_roles.sp_roles_get", Map);

    public async Task<Role?> GetByIdAsync(int id) =>
        (await ExecProcRetDataViewAsync("pkg_roles.sp_roles_get_by_id", Map, new DbParInt32("id_i", id))).FirstOrDefault();

    public Task<List<Role>> GetByNameAsync(string name) =>
        ExecProcRetDataViewAsync("pkg_roles.sp_roles_get_by_name", Map, new DbParVarChar2("name_i", name));

    public Task AddAsync(Role role) =>
        ExecProcAsync("pkg_roles.sp_roles_add", new DbParVarChar2("name_i", role.Name), new DbParVarChar2("description_i", role.Description), new DbParVarChar2("createBy_i", role.CreateBy));

    public Task UpdateAsync(Role role) =>
        ExecProcAsync("pkg_roles.sp_roles_edit", new DbParInt32("id_i", role.Id), new DbParVarChar2("name_i", role.Name),
            new DbParVarChar2("description_i", role.Description), new DbParVarChar2("updateBy_i", role.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecProcAsync("pkg_roles.sp_roles_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy));

    private static Role Map(DbRow row) => row.Audit(new Role
    {
        Id = row.Get<int>("Id"),
        Name = row.Get<string>("Name") ?? string.Empty,
        Description = row.Get<string>("Description")
    });
}
