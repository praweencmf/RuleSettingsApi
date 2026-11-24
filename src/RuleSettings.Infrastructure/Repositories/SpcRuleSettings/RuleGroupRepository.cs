namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleGroupRepository : IRuleGroupRepository
{
    private readonly IOracleExecutor _db;

    public RuleGroupRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleGroup>> GetAllAsync() => _db.QueryAsync("PKG_RULE_GROUP.sp_rule_group_get", Map);

    public Task<List<RuleGroup>> GetByMasterIdAsync(int masterId) =>
        _db.QueryAsync("PKG_RULE_GROUP.sp_rule_group_get_by_master_id", Map, ("masterId_i", masterId));

    public async Task<int> AddAsync(RuleGroup group)
    {
        var id = await _db.NextValAsync("SEQ_S_RULE_GROUP_ID");
        await _db.ExecuteAsync("PKG_RULE_GROUP.sp_rule_group_add", ("id_i", id), ("masterId_i", group.MasterId),
            ("criteria_i", group.Criteria), ("createBy_i", group.CreateBy));
        return id;
    }

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("PKG_RULE_GROUP.sp_rule_group_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static RuleGroup Map(DbRow row) => row.Audit(new RuleGroup
    {
        Id = row.Get<int>("SRG_ID"),
        MasterId = row.Get<int>("SRM_ID"),
        Criteria = row.Get<string>("SRG_CRITERIA")
    });
}
