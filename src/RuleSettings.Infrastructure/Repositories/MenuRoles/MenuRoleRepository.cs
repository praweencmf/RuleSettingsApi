namespace RuleSettings.Infrastructure.Repositories.MenuRoles;

public class MenuRoleRepository : DbRepository, IMenuRoleRepository
{
    public MenuRoleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<MenuRole>> GetByRoleIdAsync(int roleId)
    {
        DbPar dbpar = new DbParInt32("id_i", roleId);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_menu_role.sp_menu_role_get_by_role_id", dbpar), Map));
    }

    public Task<List<MenuRole>> GetByMenuItemIdAsync(int menuItemId)
    {
        DbPar dbpar = new DbParInt32("id_i", menuItemId);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_menu_role.sp_menu_role_get_by_menu_id", dbpar), Map));
    }

    public Task AddAsync(MenuRole menuRole)
    {
        var pars = new List<DbPar>
        {
            new DbParInt32("role_Id_i", menuRole.RoleId),
            new DbParInt32("menuItemId_i", menuRole.MenuItemId),
            new DbParVarChar2("createby_i", menuRole.CreateBy)
        };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("pkg_menu_role.sp_menu_role_add", pars);
        }
        else
        {
            DbMgr.ExecProc("pkg_menu_role.sp_menu_role_add", pars);
        }

        return Task.CompletedTask;
    }

    public Task DeleteByRoleIdAsync(int roleId, string deleteBy)
    {
        var pars = new List<DbPar> { new DbParInt32("id_i", roleId), new DbParVarChar2("deleteby_i", deleteBy) };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("pkg_menu_role.sp_menu_role_delete_by_role_id", pars);
        }
        else
        {
            DbMgr.ExecProc("pkg_menu_role.sp_menu_role_delete_by_role_id", pars);
        }

        return Task.CompletedTask;
    }

    private static MenuRole Map(DbRow row) => row.Audit(new MenuRole
    {
        Id = row.Get<int>("SMR_ID"),
        RoleId = row.Get<int>("SMR_ROLE_ID"),
        MenuItemId = row.Get<int>("SMR_MENU_ITEM_ID")
    });
}
