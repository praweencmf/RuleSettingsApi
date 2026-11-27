namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleGroupRepository : DbRepository, IRuleGroupRepository
{
    public RuleGroupRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleGroup>> GetAllAsync() => ExecProcRetDataViewAsync("PKG_RULE_GROUP.sp_rule_group_get", Map);

    public Task<List<RuleGroup>> GetByMasterIdAsync(int masterId) =>
        ExecProcRetDataViewAsync("PKG_RULE_GROUP.sp_rule_group_get_by_master_id", Map, new DbParInt32("masterId_i", masterId));

    public async Task<int> AddAsync(RuleGroup group)
    {
        var id = await NextValAsync("SEQ_S_RULE_GROUP_ID");
        await ExecProcAsync("PKG_RULE_GROUP.sp_rule_group_add", new DbParInt32("id_i", id), new DbParInt32("masterId_i", group.MasterId),
            new DbParVarChar2("criteria_i", group.Criteria), new DbParVarChar2("createBy_i", group.CreateBy));
        return id;
    }

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecProcAsync("PKG_RULE_GROUP.sp_rule_group_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy));

    private static RuleGroup Map(DbRow row) => row.Audit(new RuleGroup
    {
        Id = row.Get<int>("SRG_ID"),
        MasterId = row.Get<int>("SRM_ID"),
        Criteria = row.Get<string>("SRG_CRITERIA")
    });
}
