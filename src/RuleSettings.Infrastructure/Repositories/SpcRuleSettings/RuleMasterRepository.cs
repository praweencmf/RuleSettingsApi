namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleMasterRepository : DbRepository, IRuleMasterRepository
{
    public RuleMasterRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleMaster>> GetAllAsync() => QueryAsync("PKG_RULE_MASTER.sp_rule_master_get", Map);

    public async Task<RuleMaster?> GetByIdAsync(int id) =>
        (await QueryAsync("PKG_RULE_MASTER.sp_rule_master_get_by_id", Map, new DbParInt32("id_i", id))).FirstOrDefault();

    public Task<List<RuleMaster>> GetByNameAsync(string name) =>
        QueryAsync("PKG_RULE_MASTER.sp_rule_master_get_by_name", Map, new DbParVarChar2("name_i", name));

    public async Task<int> AddAsync(RuleMaster master)
    {
        var id = await NextValAsync("SEQ_S_RULE_MASTER_ID");
        await ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_add", new DbParInt32("id_i", id), new DbParVarChar2("name_i", master.Name),
            new DbParInt32("typeId_i", master.TypeId), new DbParVarChar2("createBy_i", master.CreateBy));
        return id;
    }

    public Task UpdateAsync(RuleMaster master) =>
        ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_edit", new DbParInt32("id_i", master.Id), new DbParVarChar2("name_i", master.Name),
            new DbParInt32("typeId_i", master.TypeId), new DbParVarChar2("updateBy_i", master.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy));

    private static RuleMaster Map(DbRow row) => row.Audit(new RuleMaster
    {
        Id = row.Get<int>("SRM_ID"),
        Name = row.Get<string>("SRM_NAME") ?? string.Empty,
        TypeId = row.Get<int>("SRT_ID")
    });
}
