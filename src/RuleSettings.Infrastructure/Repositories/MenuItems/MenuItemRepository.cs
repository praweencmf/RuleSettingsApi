namespace RuleSettings.Infrastructure.Repositories.MenuItems;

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
