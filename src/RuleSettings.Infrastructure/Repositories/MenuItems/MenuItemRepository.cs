namespace RuleSettings.Infrastructure.Repositories.MenuItems;

public class MenuItemRepository : DbRepository, IMenuItemRepository
{
    public MenuItemRepository(DbSession session) : base(session)
    {
    }

    public Task<List<MenuItem>> GetAllAsync() => ExecProcRetDataViewAsync("pkg_menu_items.sp_menu_items_get", Map);

    public async Task<MenuItem?> GetByIdAsync(int id) =>
        (await ExecProcRetDataViewAsync("pkg_menu_items.sp_menu_items_get_by_id", Map, new DbParInt32("id_i", id))).FirstOrDefault();

    public Task<List<MenuItem>> GetByNameAsync(string name) =>
        ExecProcRetDataViewAsync("pkg_menu_items.sp_menu_items_get_by_name", Map, new DbParVarChar2("name_i", name));

    // Replaces the legacy raw-SQL "special" query (SMI_MODULE_ID = id AND SMI_DELETEBY IS NULL).
    public async Task<List<MenuItem>> GetActiveByModuleIdAsync(int moduleId) =>
        (await GetAllAsync()).Where(m => m.ModuleId == moduleId && !m.IsDeleted).ToList();

    public Task AddAsync(MenuItem menuItem) =>
        ExecProcAsync("pkg_menu_items.sp_menu_items_add", new DbParVarChar2("name_i", menuItem.Name), new DbParInt32("sequenceNumber_i", menuItem.SequenceNumber),
            new DbParInt32("module_i", menuItem.ModuleId), new DbParVarChar2("pageUrl_i", menuItem.PageUrl), new DbParVarChar2("createby_i", menuItem.CreateBy));

    public Task UpdateAsync(MenuItem menuItem) =>
        ExecProcAsync("pkg_menu_items.sp_menu_items_edit", new DbParInt32("id_i", menuItem.Id), new DbParVarChar2("name_i", menuItem.Name),
            new DbParInt32("sequenceNumber_i", menuItem.SequenceNumber), new DbParInt32("module_i", menuItem.ModuleId),
            new DbParVarChar2("pageUrl_i", menuItem.PageUrl), new DbParVarChar2("updateBy_i", menuItem.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecProcAsync("pkg_menu_items.sp_menu_items_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteby_i", deleteBy));

    private static MenuItem Map(DbRow row) => row.Audit(new MenuItem
    {
        Id = row.Get<int>("SMI_ID"),
        Name = row.Get<string>("SMI_NAME") ?? string.Empty,
        SequenceNumber = row.Get<int>("SMI_SEQUENCE_NUMBER"),
        ModuleId = row.Get<int>("SMI_MODULE_ID"),
        PageUrl = row.Get<string>("SMI_PAGE_URL")
    });
}
