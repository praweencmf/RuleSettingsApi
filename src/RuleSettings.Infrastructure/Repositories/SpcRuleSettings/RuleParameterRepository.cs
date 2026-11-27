namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleParameterRepository : DbRepository, IRuleParameterRepository
{
    public RuleParameterRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleParameter>> GetAllAsync() => ExecProcRetDataViewAsync("PKG_RULE_PARAMETERS.sp_rule_parameters_get", Map);

    public Task<List<RuleParameter>> GetByNameAsync(string name) =>
        ExecProcRetDataViewAsync("PKG_RULE_PARAMETERS.sp_rule_params_get_by_name", Map, new DbParVarChar2("name_i", name));

    private static RuleParameter Map(DbRow row) => row.Audit(new RuleParameter
    {
        Id = row.Get<int>("SRP_ID"),
        Name = row.Get<string>("SRP_NAME") ?? string.Empty
    });
}
