using RuleSettings.Application.Exceptions;
using RuleSettings.Application.Repositories;
using RuleSettings.Domain.Entities;
using RuleSettings.Infrastructure.Data;

namespace RuleSettings.Infrastructure.Repositories;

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

public class RuleMasterRepository : IRuleMasterRepository
{
    private readonly IOracleExecutor _db;

    public RuleMasterRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleMaster>> GetAllAsync() => _db.QueryAsync("PKG_RULE_MASTER.sp_rule_master_get", Map);

    public async Task<RuleMaster?> GetByIdAsync(int id) =>
        (await _db.QueryAsync("PKG_RULE_MASTER.sp_rule_master_get_by_id", Map, ("id_i", id))).FirstOrDefault();

    public Task<List<RuleMaster>> GetByNameAsync(string name) =>
        _db.QueryAsync("PKG_RULE_MASTER.sp_rule_master_get_by_name", Map, ("name_i", name));

    public async Task<int> AddAsync(RuleMaster master)
    {
        var id = await _db.NextValAsync("SEQ_S_RULE_MASTER_ID");
        await _db.ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_add", ("id_i", id), ("name_i", master.Name),
            ("typeId_i", master.TypeId), ("createBy_i", master.CreateBy));
        return id;
    }

    public Task UpdateAsync(RuleMaster master) =>
        _db.ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_edit", ("id_i", master.Id), ("name_i", master.Name),
            ("typeId_i", master.TypeId), ("updateBy_i", master.UpdateBy));

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("PKG_RULE_MASTER.sp_rule_master_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static RuleMaster Map(DbRow row) => row.Audit(new RuleMaster
    {
        Id = row.Get<int>("SRM_ID"),
        Name = row.Get<string>("SRM_NAME") ?? string.Empty,
        TypeId = row.Get<int>("SRT_ID")
    });
}

public class RuleGroupRepository : IRuleGroupRepository
{
    private readonly IOracleExecutor _db;

    public RuleGroupRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<RuleGroup>> GetAllAsync() => _db.QueryAsync("PKG_RULE_GROUP.sp_rule_group_get", Map);

    public Task<List<RuleGroup>> GetByMasterIdAsync(int masterId) =>
        _db.QueryAsync("PKG_RULE_GROUP.sp_rule_group_get_by_master_id", Map, ("masterId_i", masterId));

    public async Task<int> AddAsync(RuleGroup group)
    {
        var id = await _db.NextValAsync("SEQ_S_RULE_GROUP_ID");
        await _db.ExecuteAsync("PKG_RULE_GROUP.sp_rule_group_add", ("id_i", id), ("masterId_i", group.MasterId),
            ("criteria_i", group.Criteria), ("createBy_i", group.CreateBy));
        return id;
    }

    public Task DeleteAsync(int id, string deleteBy) =>
        _db.ExecuteAsync("PKG_RULE_GROUP.sp_rule_group_delete", ("id_i", id), ("deleteBy_i", deleteBy));

    private static RuleGroup Map(DbRow row) => row.Audit(new RuleGroup
    {
        Id = row.Get<int>("SRG_ID"),
        MasterId = row.Get<int>("SRM_ID"),
        Criteria = row.Get<string>("SRG_CRITERIA")
    });
}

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

public class ProtosDataRepository : IProtosDataRepository
{
    private readonly IOracleExecutor _db;

    public ProtosDataRepository(IOracleExecutor db)
    {
        _db = db;
    }

    public Task<List<ProtosData>> GetFacilityProdLevelsAsync() =>
        _db.QueryAsync("pkg_protos_data.get_facility_prodlevel_info", row => new ProtosData
        {
            Facility = row.Get<string>("cfa_facility"),
            ProdLevel = row.Get<string>("cpl_name")
        });

    public Task<List<ProtosData>> GetProductsAsync(string facility, string prodLevel) =>
        _db.QueryAsync("pkg_protos_data.get_products_info", row => new ProtosData
        {
            Facility = row.Get<string>("cfa_facility"),
            ProdLevel = row.Get<string>("cpl_name"),
            Product = row.Get<string>("spr_product"),
            ProductType = row.Get<string>("spr_product_type"),
            ProductClass = row.Get<string>("spr_product_class"),
            ProductGroup = row.Get<string>("spr_product_group")
        }, ("facility_i", facility), ("prodlevel_i", prodLevel));
}

public class AuthRepository : IAuthRepository
{
    private readonly IOracleExecutor _db;

    public AuthRepository(IOracleExecutor db)
    {
        _db = db;
    }

    // sp_validate_user_login raises ORA-20000..20999 for rejected credentials.
    public async Task ValidateLoginAsync(string userId, string password, string terminal, string appName, string appVersion)
    {
        try
        {
            await _db.ExecuteAsync("PKG_USER_LOG_IN.sp_validate_user_login", ("userId_i", userId), ("password_i", password),
                ("terminal_i", terminal), ("appname_i", appName), ("appversion_i", appVersion));
        }
        catch (DatabaseException ex) when (ex.ErrorNumber is >= 20000 and <= 20999)
        {
            throw new UnauthorizedException(ex.Message);
        }
    }

    public Task<List<UserGroupLogin>> GetUserGroupsAsync(string userId) =>
        _db.QueryAsync("PKG_USER_LOG_IN.sp_get_user_group_by_fac",
            row => new UserGroupLogin(row.Get<string>("SUS_NAME") ?? userId, row.Get<string>("SGR_NAME") ?? string.Empty),
            ("userId_i", userId));
}
