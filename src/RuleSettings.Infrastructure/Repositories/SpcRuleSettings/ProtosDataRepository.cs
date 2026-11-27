namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

public class ProtosDataRepository : DbRepository, IProtosDataRepository
{
    public ProtosDataRepository(DbSession session) : base(session)
    {
    }

    public Task<List<ProtosData>> GetFacilityProdLevelsAsync() =>
        ExecProcRetDataViewAsync("pkg_protos_data.get_facility_prodlevel_info", row => new ProtosData
        {
            Facility = row.Get<string>("cfa_facility"),
            ProdLevel = row.Get<string>("cpl_name")
        });

    public Task<List<ProtosData>> GetProductsAsync(string facility, string prodLevel) =>
        ExecProcRetDataViewAsync("pkg_protos_data.get_products_info", row => new ProtosData
        {
            Facility = row.Get<string>("cfa_facility"),
            ProdLevel = row.Get<string>("cpl_name"),
            Product = row.Get<string>("spr_product"),
            ProductType = row.Get<string>("spr_product_type"),
            ProductClass = row.Get<string>("spr_product_class"),
            ProductGroup = row.Get<string>("spr_product_group")
        }, new DbParVarChar2("facility_i", facility), new DbParVarChar2("prodlevel_i", prodLevel));
}
