namespace RuleSettings.Infrastructure.Repositories;

public class MenuItemRepository : DbRepository, IMenuItemRepository
{
    public MenuItemRepository(DbSession session) : base(session)
    {
    }

    public Task<List<MenuItem>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_menu_items.sp_menu_items_get"), Map));

    public Task<MenuItem?> GetByIdAsync(int id)
    {
        DbPar dbpar = new DbParInt32("id_i", id);
        var dv = DbMgr.ExecProcRetDataView("pkg_menu_items.sp_menu_items_get_by_id", dbpar);
        return Task.FromResult(ToList(dv, Map).FirstOrDefault());
    }

    public Task<List<MenuItem>> GetByNameAsync(string name)
    {
        DbPar dbpar = new DbParVarChar2("name_i", name);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_menu_items.sp_menu_items_get_by_name", dbpar), Map));
    }

    // Replaces the legacy raw-SQL "special" query (SMI_MODULE_ID = id AND SMI_DELETEBY IS NULL).
    public async Task<List<MenuItem>> GetActiveByModuleIdAsync(int moduleId) =>
        (await GetAllAsync()).Where(m => m.ModuleId == moduleId && !m.IsDeleted).ToList();

    /// <summary>Persists a menu item and reports a concurrent missing module safely. Author: Praween Kumar.</summary>
    public Task AddAsync(MenuItem menuItem)
    {
        var pars = new List<DbPar>
        {
            new DbParVarChar2("name_i", menuItem.Name),
            new DbParInt32("sequenceNumber_i", menuItem.SequenceNumber),
            new DbParInt32("module_i", menuItem.ModuleId),
            new DbParVarChar2("pageUrl_i", menuItem.PageUrl),
            new DbParVarChar2("createby_i", menuItem.CreateBy)
        };
        try { DbMgr.ExecProc("pkg_menu_items.sp_menu_items_add", pars); }
        catch (Exception ex) when (DbErrors.IsMenuModuleForeignKey(ex))
        {
            throw new System.ComponentModel.DataAnnotations.ValidationException(
                $"Module '{menuItem.ModuleId}' was not found or is deleted.");
        }
        return Task.CompletedTask;
    }

    /// <summary>Updates a menu item and reports a concurrent missing module safely. Author: Praween Kumar.</summary>
    public Task UpdateAsync(MenuItem menuItem)
    {
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", menuItem.Id),
            new DbParVarChar2("name_i", menuItem.Name),
            new DbParInt32("sequenceNumber_i", menuItem.SequenceNumber),
            new DbParInt32("module_i", menuItem.ModuleId),
            new DbParVarChar2("pageUrl_i", menuItem.PageUrl),
            new DbParVarChar2("updateBy_i", menuItem.UpdateBy)
        };
        try { DbMgr.ExecProc("pkg_menu_items.sp_menu_items_edit", pars); }
        catch (Exception ex) when (DbErrors.IsMenuModuleForeignKey(ex))
        {
            throw new System.ComponentModel.DataAnnotations.ValidationException(
                $"Module '{menuItem.ModuleId}' was not found or is deleted.");
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> { new DbParInt32("id_i", id), new DbParVarChar2("deleteby_i", deleteBy) };
        DbMgr.ExecProc("pkg_menu_items.sp_menu_items_delete", pars);
        return Task.CompletedTask;
    }

    private static MenuItem Map(DbRow row) => row.Audit(new MenuItem
    {
        Id = row.Get<int>("SMI_ID"),
        Name = row.Get<string>("SMI_NAME") ?? string.Empty,
        SequenceNumber = row.Get<int>("SMI_SEQUENCE_NUMBER"),
        ModuleId = row.Get<int>("SMI_MODULE_ID"),
        PageUrl = row.Get<string>("SMI_PAGE_URL")
    });
}
