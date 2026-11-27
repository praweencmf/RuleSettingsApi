namespace RuleSettings.Infrastructure.Repositories.UserGroupRoles;

public class UserGroupRoleRepository : DbRepository, IUserGroupRoleRepository
{
    public UserGroupRoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<UserGroupRole>> GetAllAsync() => ExecProcRetDataViewAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_get", Map);

    public async Task<UserGroupRole?> GetByIdAsync(int id) =>
        (await ExecProcRetDataViewAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_get_by_id", Map, new DbParInt32("id_i", id))).FirstOrDefault();

    public Task<List<UserGroupRole>> GetByNameAsync(string name) =>
        ExecProcRetDataViewAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_get_by_name", Map, new DbParVarChar2("name_i", name));

    public Task AddAsync(UserGroupRole group) =>
        ExecProcAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_add", new DbParVarChar2("name_i", group.Name),
            new DbParVarChar2("description_i", group.Description), new DbParVarChar2("createBy_i", group.CreateBy));

    public Task UpdateAsync(UserGroupRole group) =>
        ExecProcAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_edit", new DbParInt32("id_i", group.Id), new DbParVarChar2("name_i", group.Name),
            new DbParVarChar2("description_i", group.Description), new DbParVarChar2("updateBy_i", group.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecProcAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy));

    private static UserGroupRole Map(DbRow row) => row.Audit(new UserGroupRole
    {
        Id = row.Get<int>("Id"),
        Name = row.Get<string>("Name") ?? string.Empty,
        Description = row.Get<string>("Description")
    });
}
