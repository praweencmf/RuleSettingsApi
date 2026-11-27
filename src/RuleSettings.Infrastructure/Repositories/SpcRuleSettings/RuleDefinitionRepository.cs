namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleDefinitionRepository : DbRepository, IRuleDefinitionRepository
{
    public RuleDefinitionRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleDefinition>> GetAllAsync() => ExecProcRetDataViewAsync("PKG_RULE_DEFINITION.sp_rule_def_get", Map);

    public Task<List<RuleDefinition>> GetByGroupIdAsync(int groupId) =>
        ExecProcRetDataViewAsync("PKG_RULE_DEFINITION.sp_rule_def_get_by_groupId", Map, new DbParInt32("groupId_i", groupId));

    public Task<List<RuleDefinition>> GetByParameterIdAsync(int parameterId) =>
        ExecProcRetDataViewAsync("PKG_RULE_DEFINITION.sp_rule_def_get_by_paramid", Map, new DbParInt32("paramId_i", parameterId));

    public async Task<int> AddAsync(RuleDefinition definition)
    {
        var id = await NextValAsync("SEQ_S_RULE_DEFINITION_ID");
        await ExecProcAsync("PKG_RULE_DEFINITION.sp_rule_def_add", new DbParInt32("id_i", id), new DbParInt32("groupId_i", definition.GroupId),
            new DbParInt32("paramId_i", definition.ParameterId), new DbParVarChar2("paramValue_i", definition.Value), new DbParVarChar2("createBy_i", definition.CreateBy));
        return id;
    }

    public Task DeleteAsync(int id, string deleteBy) =>
        ExecProcAsync("PKG_RULE_DEFINITION.sp_rule_def_delete", new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy));

    private static RuleDefinition Map(DbRow row) => row.Audit(new RuleDefinition
    {
        Id = row.Get<int>("SRD_ID"),
        GroupId = row.Get<int>("SRG_ID"),
        ParameterId = row.Get<int>("SRP_ID"),
        Value = row.Get<string>("SRD_VALUE")
    });
}
