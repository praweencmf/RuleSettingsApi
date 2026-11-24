namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleDefinitionRepository : IRuleDefinitionRepository
{
    private readonly IOracleExecutor _db;

    public RuleDefinitionRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleDefinition>> GetAllAsync() => _db.QueryAsync("PKG_RULE_DEFINITION.sp_rule_def_get", Map);

    public Task<List<RuleDefinition>> GetByGroupIdAsync(int groupId) =>
        _db.QueryAsync("PKG_RULE_DEFINITION.sp_rule_def_get_by_groupId", Map, ("groupId_i", groupId));

    public Task<List<RuleDefinition>> GetByParameterIdAsync(int parameterId) =>
        _db.QueryAsync("PKG_RULE_DEFINITION.sp_rule_def_get_by_paramid", Map, ("paramId_i", parameterId));

    public async Task<int> AddAsync(RuleDefinition definition)
    {
        var id = await _db.NextValAsync("SEQ_S_RULE_DEFINITION_ID");
        await _db.ExecuteAsync("PKG_RULE_DEFINITION.sp_rule_def_add", ("id_i", id), ("groupId_i", definition.GroupId),
            ("paramId_i", definition.ParameterId), ("paramValue_i", definition.Value), ("createBy_i", definition.CreateBy));
        return id;
    }

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("PKG_RULE_DEFINITION.sp_rule_def_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static RuleDefinition Map(DbRow row) => row.Audit(new RuleDefinition
    {
        Id = row.Get<int>("SRD_ID"),
        GroupId = row.Get<int>("SRG_ID"),
        ParameterId = row.Get<int>("SRP_ID"),
        Value = row.Get<string>("SRD_VALUE")
    });
}
