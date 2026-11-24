namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleParameterRepository : IRuleParameterRepository
{
    private readonly IOracleExecutor _db;

    public RuleParameterRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleParameter>> GetAllAsync() => _db.QueryAsync("PKG_RULE_PARAMETERS.sp_rule_parameters_get", Map);

    public Task<List<RuleParameter>> GetByNameAsync(string name) =>
        _db.QueryAsync("PKG_RULE_PARAMETERS.sp_rule_params_get_by_name", Map, ("name_i", name));

    private static RuleParameter Map(DbRow row) => row.Audit(new RuleParameter
    {
        Id = row.Get<int>("SRP_ID"),
        Name = row.Get<string>("SRP_NAME") ?? string.Empty
    });
}
