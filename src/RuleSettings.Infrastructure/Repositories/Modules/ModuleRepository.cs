namespace RuleSettings.Infrastructure.Repositories.Modules;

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
