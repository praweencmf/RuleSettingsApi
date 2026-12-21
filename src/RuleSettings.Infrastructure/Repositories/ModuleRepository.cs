namespace RuleSettings.Infrastructure.Repositories;

public class ModuleRepository : DbRepository, IModuleRepository
{
    public ModuleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<Module>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_modules.sp_modules_get"), Map));

    public Task<Module?> GetByIdAsync(int id)
    {
        DbPar dbpar = new DbParInt32("id_i", id);
        var dv = DbMgr.ExecProcRetDataView("pkg_modules.sp_modules_get_by_id", dbpar);
        return Task.FromResult(ToList(dv, Map).FirstOrDefault());
    }

    public Task<List<Module>> GetByNameAsync(string name)
    {
        DbPar dbpar = new DbParVarChar2("name_i", name);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("pkg_modules.sp_modules_get_by_name", dbpar), Map));
    }

    public Task AddAsync(Module module)
    {
        var pars = new List<DbPar>
        {
            new DbParVarChar2("name_i", module.Name),
            new DbParInt32("sequenceNumber_i", module.SequenceNumber),
            new DbParVarChar2("pageUrl_i", module.PageUrl),
            new DbParVarChar2("menuTableQuery_i", module.MenuTableQuery),
            new DbParVarChar2("createby_i", module.CreateBy)
        };
        DbMgr.ExecProc("pkg_modules.sp_modules_add", pars);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Module module)
    {
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", module.Id),
            new DbParVarChar2("name_i", module.Name),
            new DbParInt32("sequenceNumber_i", module.SequenceNumber),
            new DbParVarChar2("pageUrl_i", module.PageUrl),
            new DbParVarChar2("menuTableQuery_i", module.MenuTableQuery),
            new DbParVarChar2("updateBy_i", module.UpdateBy)
        };
        DbMgr.ExecProc("pkg_modules.sp_modules_edit", pars);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> 
        { 
            new DbParInt32("id_i", id), 
            new DbParVarChar2("deleteby_i", deleteBy) 
        };

        DbMgr.ExecProc("pkg_modules.sp_modules_delete", pars);

        return Task.CompletedTask;
    }

    private static Module Map(DbRow row) => row.Audit(new Module
    {
        Id = row.Get<int>("SMO_ID"),
        Name = row.Get<string>("SMO_NAME") ?? string.Empty,
        SequenceNumber = row.Get<int>("SMO_SEQUENCE_NUMBER"),
        PageUrl = row.Get<string>("SMO_PAGE_URL"),
        MenuTableQuery = row.Get<string>("SMO_MENU_TABLE_QUERY")
    });
}
