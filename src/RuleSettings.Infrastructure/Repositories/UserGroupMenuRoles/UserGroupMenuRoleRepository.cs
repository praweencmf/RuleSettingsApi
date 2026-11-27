namespace RuleSettings.Infrastructure.Repositories.UserGroupMenuRoles;

public class UserGroupMenuRoleRepository : DbRepository, IUserGroupMenuRoleRepository
{
    public UserGroupMenuRoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<UserGroupMenuRole>> GetByUserGroupIdAsync(int userGroupId) =>
        ExecProcRetDataViewAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_menu_role_get_by_ug_id", Map, new DbParInt32("ugId_i", userGroupId));

    // The legacy procedure name really contains the "memu" typo.
    public Task<List<UserGroupMenuRole>> GetByRoleIdAsync(int roleId) =>
        ExecProcRetDataViewAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_memu_role_get_by_rol_id", Map, new DbParInt32("roleId_i", roleId));

    public Task AddAsync(UserGroupMenuRole item) =>
        ExecProcAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_menu_role_add", new DbParInt32("ugId_i", item.UserGroupId),
            new DbParInt32("roleId_i", item.RoleId), new DbParVarChar2("createBy_i", item.CreateBy));

    public Task DeleteByUserGroupIdAsync(int userGroupId, string deleteBy) =>
        ExecProcAsync("PKG_USER_GROUP_MENU_ROLES.sp_ug_menu_role_del_ug_id", new DbParInt32("id_i", userGroupId), new DbParVarChar2("deleteBy_i", deleteBy));

    private static UserGroupMenuRole Map(DbRow row) => row.Audit(new UserGroupMenuRole
    {
        Id = row.Get<int>("SUGMR_ID"),
        UserGroupId = row.Get<int>("SUGMR_USER_GROUP_ROLE_ID"),
        RoleId = row.Get<int>("SUGMR_ROLE_ID")
    });
}
