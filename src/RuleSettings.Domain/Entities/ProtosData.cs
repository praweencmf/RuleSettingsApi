namespace RuleSettings.Domain.Entities;

// Facility / product-level / product information read from PKG_PROTOS_DATA.
public class ProtosData
{
    public string? Facility { get; set; }
    public string? ProdLevel { get; set; }
    public string? Product { get; set; }
    public string? ProductType { get; set; }
    public string? ProductClass { get; set; }
    public string? ProductGroup { get; set; }
}
