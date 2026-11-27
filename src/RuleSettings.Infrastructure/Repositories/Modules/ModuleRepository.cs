namespace RuleSettings.Infrastructure.Repositories.Modules;

public class ModuleRepository : DbRepository, IModuleRepository
{
    public ModuleRepository(DbSession session) : base(session)
    {
    }

    public Task<List<Module>> GetAllAsync() => ExecProcRetDataViewAsync("pkg_modules.sp_modules_get", Map);

    public async Task<Module?> GetByIdAsync(int id) =>
        (await ExecProcRetDataViewAsync("pkg_modules.sp_modules_get_by_id", Map, new DbParInt32("id_i", id))).FirstOrDefault();

    public Task<List<Module>> GetByNameAsync(string name) =>
        ExecProcRetDataViewAsync("pkg_modules.sp_modules_get_by_name", Map, new DbParVarChar2("name_i", name));

    public Task AddAsync(Module module) =>
        ExecProcAsync("pkg_modules.sp_modules_add", new DbParVarChar2("name_i", module.Name), new DbParInt32("sequenceNumber_i", module.SequenceNumber),
            new DbParVarChar2("pageUrl_i", module.PageUrl), new DbParVarChar2("menuTableQuery_i", module.MenuTableQuery), new DbParVarChar2("createby_i", module.CreateBy));

    public Task UpdateAsync(Module module) =>
        ExecProcAsync("pkg_modules.sp_modules_edit", new DbParInt32("id_i", module.Id), new DbParVarChar2("name_i", module.Name),
            new DbParInt32("sequenceNumber_i", module.SequenceNumber), new DbParVarChar2("pageUrl_i", module.PageUrl),
            new DbParVarChar2("menuTableQuery_i", module.MenuTableQuery), new DbParVarChar2("updateBy_i", module.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecProcAsync("pkg_modules.sp_modules_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteby_i", deleteBy));

    private static Module Map(DbRow row) => row.Audit(new Module
    {
        Id = row.Get<int>("SMO_ID"),
        Name = row.Get<string>("SMO_NAME") ?? string.Empty,
        SequenceNumber = row.Get<int>("SMO_SEQUENCE_NUMBER"),
        PageUrl = row.Get<string>("SMO_PAGE_URL"),
        MenuTableQuery = row.Get<string>("SMO_MENU_TABLE_QUERY")
    });
}
