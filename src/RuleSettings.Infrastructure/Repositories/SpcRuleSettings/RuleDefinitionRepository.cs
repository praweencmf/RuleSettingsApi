namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class RuleDefinitionRepository : DbRepository, IRuleDefinitionRepository
{
    public RuleDefinitionRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleDefinition>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_DEFINITION.sp_rule_def_get"), Map));

    public Task<List<RuleDefinition>> GetByGroupIdAsync(int groupId)
    {
        DbPar dbpar = new DbParInt32("groupId_i", groupId);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_DEFINITION.sp_rule_def_get_by_groupId", dbpar), Map));
    }

    public Task<List<RuleDefinition>> GetByParameterIdAsync(int parameterId)
    {
        DbPar dbpar = new DbParInt32("paramId_i", parameterId);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_DEFINITION.sp_rule_def_get_by_paramid", dbpar), Map));
    }

    public Task<int> AddAsync(RuleDefinition definition)
    {
        var id = Convert.ToInt32(DbMgr.ExecQueryRetDataView("SELECT SEQ_S_RULE_DEFINITION_ID.NEXTVAL returnValue FROM DUAL")[0][0]);
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", id),
            new DbParInt32("groupId_i", definition.GroupId),
            new DbParInt32("paramId_i", definition.ParameterId),
            new DbParVarChar2("paramValue_i", definition.Value),
            new DbParVarChar2("createBy_i", definition.CreateBy)
        };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_DEFINITION.sp_rule_def_add", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_DEFINITION.sp_rule_def_add", pars);
        }

        return Task.FromResult(id);
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> { new DbParInt32("id_i", id), new DbParVarChar2("deleteBy_i", deleteBy) };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_DEFINITION.sp_rule_def_delete", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_DEFINITION.sp_rule_def_delete", pars);
        }

        return Task.CompletedTask;
    }

    private static RuleDefinition Map(DbRow row) => row.Audit(new RuleDefinition
    {
        Id = row.Get<int>("SRD_ID"),
        GroupId = row.Get<int>("SRG_ID"),
        ParameterId = row.Get<int>("SRP_ID"),
        Value = row.Get<string>("SRD_VALUE")
    });
}
