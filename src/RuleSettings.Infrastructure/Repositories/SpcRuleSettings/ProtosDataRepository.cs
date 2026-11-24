namespace RuleSettings.Infrastructure.Repositories.SpcRuleSettings;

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
