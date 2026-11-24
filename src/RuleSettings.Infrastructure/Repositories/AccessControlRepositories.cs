using RuleSettings.Application.Repositories;
using RuleSettings.Domain.Entities;
using RuleSettings.Infrastructure.Data;

namespace RuleSettings.Infrastructure.Repositories;

public class ModuleRepository : IModuleRepository
{
    private readonly IOracleExecutor _db;

    public ModuleRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<Module>> GetAllAsync() => _db.QueryAsync("pkg_modules.sp_modules_get", Map);

    public async Task<Module?> GetByIdAsync(int id) =>
        (await _db.QueryAsync("pkg_modules.sp_modules_get_by_id", Map, ("id_i", id))).FirstOrDefault();

    public Task<List<Module>> GetByNameAsync(string name) =>
        _db.QueryAsync("pkg_modules.sp_modules_get_by_name", Map, ("name_i", name));

    public Task AddAsync(Module module) =>
        _db.ExecuteAsync("pkg_modules.sp_modules_add", ("name_i", module.Name), ("sequenceNumber_i", module.SequenceNumber),
            ("pageUrl_i", module.PageUrl), ("menuTableQuery_i", module.MenuTableQuery), ("createby_i", module.CreateBy));

    public Task UpdateAsync(Module module) =>
        _db.ExecuteAsync("pkg_modules.sp_modules_edit", ("id_i", module.Id), ("name_i", module.Name),
            ("sequenceNumber_i", module.SequenceNumber), ("pageUrl_i", module.PageUrl),
            ("menuTableQuery_i", module.MenuTableQuery), ("updateBy_i", module.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("pkg_modules.sp_modules_delete", ("id_i", id), ("deleteby_i", deleteBy));

    private static Module Map(DbRow row) => row.Audit(new Module
    {
        Id = row.Get<int>("SMO_ID"),
        Name = row.Get<string>("SMO_NAME") ?? string.Empty,
        SequenceNumber = row.Get<int>("SMO_SEQUENCE_NUMBER"),
        PageUrl = row.Get<string>("SMO_PAGE_URL"),
        MenuTableQuery = row.Get<string>("SMO_MENU_TABLE_QUERY")
    });
}

public class MenuItemRepository : IMenuItemRepository
{
    private readonly IOracleExecutor _db;

    public MenuItemRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<MenuItem>> GetAllAsync() => _db.QueryAsync("pkg_menu_items.sp_menu_items_get", Map);

    public async Task<MenuItem?> GetByIdAsync(int id) =>
        (await _db.QueryAsync("pkg_menu_items.sp_menu_items_get_by_id", Map, ("id_i", id))).FirstOrDefault();

    public Task<List<MenuItem>> GetByNameAsync(string name) =>
        _db.QueryAsync("pkg_menu_items.sp_menu_items_get_by_name", Map, ("name_i", name));

    // Replaces the legacy raw-SQL "special" query (SMI_MODULE_ID = id AND SMI_DELETEBY IS NULL).
    public async Task<List<MenuItem>> GetActiveByModuleIdAsync(int moduleId) =>
        (await GetAllAsync()).Where(m => m.ModuleId == moduleId && !m.IsDeleted).ToList();

    public Task AddAsync(MenuItem menuItem) =>
        _db.ExecuteAsync("pkg_menu_items.sp_menu_items_add", ("name_i", menuItem.Name), ("sequenceNumber_i", menuItem.SequenceNumber),
            ("module_i", menuItem.ModuleId), ("pageUrl_i", menuItem.PageUrl), ("createby_i", menuItem.CreateBy));

    public Task UpdateAsync(MenuItem menuItem) =>
        _db.ExecuteAsync("pkg_menu_items.sp_menu_items_edit", ("id_i", menuItem.Id), ("name_i", menuItem.Name),
            ("sequenceNumber_i", menuItem.SequenceNumber), ("module_i", menuItem.ModuleId),
            ("pageUrl_i", menuItem.PageUrl), ("updateBy_i", menuItem.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("pkg_menu_items.sp_menu_items_delete", ("id_i", id), ("deleteby_i", deleteBy));

    private static MenuItem Map(DbRow row) => row.Audit(new MenuItem
    {
        Id = row.Get<int>("SMI_ID"),
        Name = row.Get<string>("SMI_NAME") ?? string.Empty,
        SequenceNumber = row.Get<int>("SMI_SEQUENCE_NUMBER"),
        ModuleId = row.Get<int>("SMI_MODULE_ID"),
        PageUrl = row.Get<string>("SMI_PAGE_URL")
    });
}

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
