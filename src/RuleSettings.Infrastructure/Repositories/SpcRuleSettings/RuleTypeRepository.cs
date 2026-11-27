namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleTypeRepository : DbRepository, IRuleTypeRepository
{
    public RuleTypeRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleType>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RTT_RULE_TYPES.sp_rule_types_get"), row => row.Audit(new RuleType
        {
            Id = row.Get<int>("SRT_ID"),
            Name = row.Get<string>("SRT_NAME") ?? string.Empty,
            Unit = row.Get<string>("SRT_UNIT")
        })));
}
