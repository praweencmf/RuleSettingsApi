namespace RuleSettings.Domain.Entities;

// Aggregate view of a RuleMaster with its RuleGroups / RuleDefinitions flattened.
public class SpcRuleSetting : Entity
{
    public string Name { get; set; } = string.Empty;
    public string CheckType { get; set; } = string.Empty;
    public int RuleTypeId { get; set; }
    public string Facility { get; set; } = string.Empty;
    public string ProdLevel { get; set; } = string.Empty;
    public int CheckFreq { get; set; }
    public string? Criteria { get; set; }
    public string? Product { get; set; }
    public List<string> Products { get; set; } = new();
    public List<string> SeriesProducts { get; set; } = new();
}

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
