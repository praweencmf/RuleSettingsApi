namespace RuleSettings.Infrastructure.Repositories.UserGroupRoles;

public class UserGroupRoleRepository : DbRepository, IUserGroupRoleRepository
{
    public UserGroupRoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<UserGroupRole>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_USER_GROUP_ROLES.sp_u_group_roles_get"), Map));

    public Task<UserGroupRole?> GetByIdAsync(int id)
    {
        DbPar dbpar = new DbParInt32("id_i", id);
        var dv = DbMgr.ExecProcRetDataView("PKG_USER_GROUP_ROLES.sp_u_group_roles_get_by_id", dbpar);
        return Task.FromResult(ToList(dv, Map).FirstOrDefault());
    }

    public Task<List<UserGroupRole>> GetByNameAsync(string name)
    {
        DbPar dbpar = new DbParVarChar2("name_i", name);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_USER_GROUP_ROLES.sp_u_group_roles_get_by_name", dbpar), Map));
    }

    public Task AddAsync(UserGroupRole group)
    {
        var pars = new List<DbPar>
        {
            new DbParVarChar2("name_i", group.Name),
            new DbParVarChar2("description_i", group.Description),
            new DbParVarChar2("createBy_i", group.CreateBy)
        };
        DbMgr.ExecProc("PKG_USER_GROUP_ROLES.sp_u_group_roles_add", pars);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(UserGroupRole group)
    {
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", group.Id),
            new DbParVarChar2("name_i", group.Name),
            new DbParVarChar2("description_i", group.Description),
            new DbParVarChar2("updateBy_i", group.UpdateBy)
        };
        DbMgr.ExecProc("PKG_USER_GROUP_ROLES.sp_u_group_roles_edit", pars);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> { new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy) };
        DbMgr.ExecProc("PKG_USER_GROUP_ROLES.sp_u_group_roles_delete", pars);
        return Task.CompletedTask;
    }

    private static UserGroupRole Map(DbRow row) => row.Audit(new UserGroupRole
    {
        Id = row.Get<int>("Id"),
        Name = row.Get<string>("Name") ?? string.Empty,
        Description = row.Get<string>("Description")
    });
}
