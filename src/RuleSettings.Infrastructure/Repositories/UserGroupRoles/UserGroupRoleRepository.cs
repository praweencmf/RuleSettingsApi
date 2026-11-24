namespace RuleSettings.Infrastructure.Repositories.UserGroupRoles;

public class UserGroupRoleRepository : IUserGroupRoleRepository
{
    private readonly IOracleExecutor _db;

    public UserGroupRoleRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<UserGroupRole>> GetAllAsync() => _db.QueryAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_get", Map);

    public async Task<UserGroupRole?> GetByIdAsync(int id) =>
        (await _db.QueryAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_get_by_id", Map, ("id_i", id))).FirstOrDefault();

    public Task<List<UserGroupRole>> GetByNameAsync(string name) =>
        _db.QueryAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_get_by_name", Map, ("name_i", name));

    public Task AddAsync(UserGroupRole group) =>
        _db.ExecuteAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_add", ("name_i", group.Name),
            ("description_i", group.Description), ("createBy_i", group.CreateBy));

    public Task UpdateAsync(UserGroupRole group) =>
        _db.ExecuteAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_edit", ("id_i", group.Id), ("name_i", group.Name),
            ("description_i", group.Description), ("updateBy_i", group.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("PKG_USER_GROUP_ROLES.sp_u_group_roles_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static UserGroupRole Map(DbRow row) => row.Audit(new UserGroupRole
    {
        Id = row.Get<int>("Id"),
        Name = row.Get<string>("Name") ?? string.Empty,
        Description = row.Get<string>("Description")
    });
}
