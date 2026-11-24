namespace RuleSettings.Infrastructure.Repositories.MenuRoles;

public class MenuRoleRepository : IMenuRoleRepository
{
    private readonly IOracleExecutor _db;

    public MenuRoleRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<MenuRole>> GetByRoleIdAsync(int roleId) =>
        _db.QueryAsync("pkg_menu_role.sp_menu_role_get_by_role_id", Map, ("id_i", roleId));

    public Task<List<MenuRole>> GetByMenuItemIdAsync(int menuItemId) =>
        _db.QueryAsync("pkg_menu_role.sp_menu_role_get_by_menu_id", Map, ("id_i", menuItemId));

    public Task AddAsync(MenuRole menuRole) =>
        _db.ExecuteAsync("pkg_menu_role.sp_menu_role_add", ("role_Id_i", menuRole.RoleId),
            ("menuItemId_i", menuRole.MenuItemId), ("createby_i", menuRole.CreateBy));

    public Task DeleteByRoleIdAsync(int roleId, string deleteBy) =>
        _db.ExecuteAsync("pkg_menu_role.sp_menu_role_delete_by_role_id", ("id_i", roleId), ("deleteby_i", deleteBy));

    private static MenuRole Map(DbRow row) => row.Audit(new MenuRole
    {
        Id = row.Get<int>("SMR_ID"),
        RoleId = row.Get<int>("SMR_ROLE_ID"),
        MenuItemId = row.Get<int>("SMR_MENU_ITEM_ID")
    });
}
