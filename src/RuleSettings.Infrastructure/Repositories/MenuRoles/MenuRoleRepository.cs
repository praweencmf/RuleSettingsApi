namespace RuleSettings.Infrastructure.Repositories.MenuRoles;

public class MenuRoleRepository : DbRepository, IMenuRoleRepository
{
    public MenuRoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<MenuRole>> GetByRoleIdAsync(int roleId) =>
        ExecProcRetDataViewAsync("pkg_menu_role.sp_menu_role_get_by_role_id", Map, new DbParInt32("id_i", roleId));

    public Task<List<MenuRole>> GetByMenuItemIdAsync(int menuItemId) =>
        ExecProcRetDataViewAsync("pkg_menu_role.sp_menu_role_get_by_menu_id", Map, new DbParInt32("id_i", menuItemId));

    public Task AddAsync(MenuRole menuRole) =>
        ExecProcAsync("pkg_menu_role.sp_menu_role_add", new DbParInt32("role_Id_i", menuRole.RoleId),
            new DbParInt32("menuItemId_i", menuRole.MenuItemId), new DbParVarChar2("createby_i", menuRole.CreateBy));

    public Task DeleteByRoleIdAsync(int roleId, string deleteBy) =>
        ExecProcAsync("pkg_menu_role.sp_menu_role_delete_by_role_id", new DbParInt32("id_i", roleId), new DbParVarChar2("deleteby_i", deleteBy));

    private static MenuRole Map(DbRow row) => row.Audit(new MenuRole
    {
        Id = row.Get<int>("SMR_ID"),
        RoleId = row.Get<int>("SMR_ROLE_ID"),
        MenuItemId = row.Get<int>("SMR_MENU_ITEM_ID")
    });
}
