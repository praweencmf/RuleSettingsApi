namespace RuleSettings.Infrastructure.Repositories.UserGroupMenuRoles;

public class UserGroupMenuRoleRepository : IUserGroupMenuRoleRepository
{
    private readonly IOracleExecutor _db;

    public UserGroupMenuRoleRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<UserGroupMenuRole>> GetByUserGroupIdAsync(int userGroupId) =>
        _db.QueryAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_menu_role_get_by_ug_id", Map, ("ugId_i", userGroupId));

    // The legacy procedure name really contains the "memu" typo.
    public Task<List<UserGroupMenuRole>> GetByRoleIdAsync(int roleId) =>
        _db.QueryAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_memu_role_get_by_rol_id", Map, ("roleId_i", roleId));

    public Task AddAsync(UserGroupMenuRole item) =>
        _db.ExecuteAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_menu_role_add", ("ugId_i", item.UserGroupId),
            ("roleId_i", item.RoleId), ("createBy_i", item.CreateBy));

    public Task DeleteByUserGroupIdAsync(int userGroupId, string deleteBy) =>
        _db.ExecuteAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_menu_role_del_ug_id", ("id_i", userGroupId), ("deleteBy_i", deleteBy));

    private static UserGroupMenuRole Map(DbRow row) => row.Audit(new UserGroupMenuRole
    {
        Id = row.Get<int>("SUGMR_ID"),
        UserGroupId = row.Get<int>("SUGMR_USER_GROUP_ROLE_ID"),
        RoleId = row.Get<int>("SUGMR_ROLE_ID")
    });
}
