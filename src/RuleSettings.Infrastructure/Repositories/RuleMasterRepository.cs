namespace RuleSettings.Infrastructure.Repositories;

public class RuleMasterRepository : DbRepository, IRuleMasterRepository
{
    public RuleMasterRepository(DbSession session) : base(session)
    {
    }

    public Task<List<RuleMaster>> GetAllAsync() =>
        Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_MASTER.sp_rule_master_get"), Map));

    public Task<RuleMaster?> GetByIdAsync(int id)
    {
        DbPar dbpar = new DbParInt32("id_i", id);
        var dv = DbMgr.ExecProcRetDataView("PKG_RULE_MASTER.sp_rule_master_get_by_id", dbpar);
        return Task.FromResult(ToList(dv, Map).FirstOrDefault());
    }

    public Task<List<RuleMaster>> GetByNameAsync(string name)
    {
        DbPar dbpar = new DbParVarChar2("name_i", name);
        return Task.FromResult(ToList(DbMgr.ExecProcRetDataView("PKG_RULE_MASTER.sp_rule_master_get_by_name", dbpar), Map));
    }

    public Task<int> AddAsync(RuleMaster master)
    {
        var id = Convert.ToInt32(DbMgr.ExecQueryRetDataView("SELECT SEQ_S_RULE_MASTER_ID.NEXTVAL returnValue FROM DUAL")[0][0]);
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", id),
            new DbParVarChar2("name_i", master.Name),
            new DbParInt32("typeId_i", master.TypeId),
            new DbParVarChar2("createBy_i", master.CreateBy)
        };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_MASTER.sp_rule_master_add", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_MASTER.sp_rule_master_add", pars);
        }

        return Task.FromResult(id);
    }

    public Task UpdateAsync(RuleMaster master)
    {
        var pars = new List<DbPar>
        {
            new DbParInt32("id_i", master.Id),
            new DbParVarChar2("name_i", master.Name),
            new DbParInt32("typeId_i", master.TypeId),
            new DbParVarChar2("updateBy_i", master.UpdateBy)
        };
        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_MASTER.sp_rule_master_edit", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_MASTER.sp_rule_master_edit", pars);
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, string deleteBy)
    {
        var pars = new List<DbPar> 
        {
            new DbParInt32("id_i", id), 
            new DbParVarChar2("deleteBy_i", deleteBy) 
        };

        if (Transaction != null)
        {
            Transaction.ExecProcWithParameters("PKG_RULE_MASTER.sp_rule_master_delete", pars);
        }
        else
        {
            DbMgr.ExecProc("PKG_RULE_MASTER.sp_rule_master_delete", pars);
        }

        return Task.CompletedTask;
    }

    private static RuleMaster Map(DbRow row) => row.Audit(new RuleMaster
    {
        Id = row.Get<int>("SRM_ID"),
        Name = row.Get<string>("SRM_NAME") ?? string.Empty,
        TypeId = row.Get<int>("SRT_ID")
    });
}
