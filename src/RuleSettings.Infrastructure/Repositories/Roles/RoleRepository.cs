namespace RuleSettings.Infrastructure.Repositories.Roles;

public class RoleRepository : DbRepository, IRoleRepository
{
    public RoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<Role>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_roles.sp_roles_get"), Map));

    public Task<Role?> GetByIdAsync(int id)
    {
        DbPar dbpar = new DbParInt32("id_i", id);
        var dv = DbMgr.ExecProcRetDataView("pkg_roles.sp_roles_get_by_id", dbpar);
        return Task.FromResult(ToList(dv, Map).FirstOrDefault());
    }

    public Task<List<Role>> GetByNameAsync(string name)
    {
        DbPar dbpar = new DbParVarChar2("name_i", name);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_roles.sp_roles_get_by_name", dbpar), Map));
    }

    public Task AddAsync(Role role)
    {
        var pars = new List<DbPar>
        {
            new DbParVarChar2("name_i", role.Name),
            new DbParVarChar2("description_i", role.Description),
            new DbParVarChar2("createBy_i", role.CreateBy)
        };
        DbMgr.ExecProc("pkg_roles.sp_roles_add", pars);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Role role)
    {
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", role.Id),
            new DbParVarChar2("name_i", role.Name),
            new DbParVarChar2("description_i", role.Description),
            new DbParVarChar2("updateBy_i", role.UpdateBy)
        };
        DbMgr.ExecProc("pkg_roles.sp_roles_edit", pars);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> { new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy) };
        DbMgr.ExecProc("pkg_roles.sp_roles_delete", pars);
        return Task.CompletedTask;
    }

    private static Role Map(DbRow row) => row.Audit(new Role
    {
        Id = row.Get<int>("Id"),
        Name = row.Get<string>("Name") ?? string.Empty,
        Description = row.Get<string>("Description")
    });
}
