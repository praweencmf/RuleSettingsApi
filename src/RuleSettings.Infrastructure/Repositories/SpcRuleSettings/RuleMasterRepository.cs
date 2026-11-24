namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleMasterRepository : IRuleMasterRepository
{
    private readonly IOracleExecutor _db;

    public RuleMasterRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleMaster>> GetAllAsync() => _db.QueryAsync("PKG_RULE_MASTER.sp_rule_master_get", Map);

    public async Task<RuleMaster?> GetByIdAsync(int id) =>
        (await _db.QueryAsync("PKG_RULE_MASTER.sp_rule_master_get_by_id", Map, ("id_i", id))).FirstOrDefault();

    public Task<List<RuleMaster>> GetByNameAsync(string name) =>
        _db.QueryAsync("PKG_RULE_MASTER.sp_rule_master_get_by_name", Map, ("name_i", name));

    public async Task<int> AddAsync(RuleMaster master)
    {
        var id = await _db.NextValAsync("SEQ_S_RULE_MASTER_ID");
        await _db.ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_add", ("id_i", id), ("name_i", master.Name),
            ("typeId_i", master.TypeId), ("createBy_i", master.CreateBy));
        return id;
    }

    public Task UpdateAsync(RuleMaster master) =>
        _db.ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_edit", ("id_i", master.Id), ("name_i", master.Name),
            ("typeId_i", master.TypeId), ("updateBy_i", master.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static RuleMaster Map(DbRow row) => row.Audit(new RuleMaster
    {
        Id = row.Get<int>("SRM_ID"),
        Name = row.Get<string>("SRM_NAME") ?? string.Empty,
        TypeId = row.Get<int>("SRT_ID")
    });
}
