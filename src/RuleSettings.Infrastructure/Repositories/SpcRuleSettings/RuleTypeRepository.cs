namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleTypeRepository : IRuleTypeRepository
{
    private readonly IOracleExecutor _db;

    public RuleTypeRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleType>> GetAllAsync() =>
        _db.QueryAsync("PKG_RTT_RULE_TYPES.sp_rule_types_get", row => row.Audit(new RuleType
        {
            Id = row.Get<int>("SRT_ID"),
            Name = row.Get<string>("SRT_NAME") ?? string.Empty,
            Unit = row.Get<string>("SRT_UNIT")
        }));
}
