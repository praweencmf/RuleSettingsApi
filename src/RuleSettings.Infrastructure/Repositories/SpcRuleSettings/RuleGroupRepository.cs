namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleGroupRepository : DbRepository, IRuleGroupRepository
{
    public RuleGroupRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleGroup>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_GROUP.sp_rule_group_get"), Map));

    public Task<List<RuleGroup>> GetByMasterIdAsync(int masterId)
    {
        DbPar dbpar = new DbParInt32("masterId_i", masterId);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_GROUP.sp_rule_group_get_by_master_id", dbpar), Map));
    }

    public Task<int> AddAsync(RuleGroup group)
    {
        var id = Convert.ToInt32(DbMgr.ExecQueryRetDataView("SELECT SEQ_S_RULE_GROUP_ID.NEXTVAL returnValue FROM DUAL")[0][0]);
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", id),
            new DbParInt32("masterId_i", group.MasterId),
            new DbParVarChar2("criteria_i", group.Criteria),
            new DbParVarChar2("createBy_i", group.CreateBy)
        };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_GROUP.sp_rule_group_add", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_GROUP.sp_rule_group_add", pars);
        }

        return Task.FromResult(id);
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> { new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy) };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_GROUP.sp_rule_group_delete", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_GROUP.sp_rule_group_delete", pars);
        }

        return Task.CompletedTask;
    }

    private static RuleGroup Map(DbRow row) => row.Audit(new RuleGroup
    {
        Id = row.Get<int>("SRG_ID"),
        MasterId = row.Get<int>("SRM_ID"),
        Criteria = row.Get<string>("SRG_CRITERIA")
    });
}
