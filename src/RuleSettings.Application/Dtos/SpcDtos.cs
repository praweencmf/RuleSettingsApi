using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public class SpcRuleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;

    [Required, RegularExpression("^(SPC_GROUP|SPC_REFERENCE)$", ErrorMessage = "CheckType must be SPC_GROUP or SPC_REFERENCE.")]
    public string CheckType { get; set; } = string.Empty;

    [Required] public string Facility { get; set; } = string.Empty;
    [Required] public string ProdLevel { get; set; } = string.Empty;
    public int CheckFreq { get; set; }
    public string? Criteria { get; set; }

    // SPC_GROUP: one rule group per product.
    public List<string> Products { get; set; } = new();

    // SPC_REFERENCE: a single product checked against its series products.
    public string? Product { get; set; }
    public List<string> SeriesProducts { get; set; } = new();
}

public class SpcRuleResponse
{
    public int Id { get; set; }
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
    public string? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
}

public class FacilityProdLevelResponse
{
    public List<string> Facilities { get; set; } = new();
    public List<string> ProdLevels { get; set; } = new();
}

public class ProductResponse
{
    public string? Product { get; set; }
    public string? ProductType { get; set; }
    public string? ProductClass { get; set; }
    public string? ProductGroup { get; set; }
    public bool IsSelected { get; set; }
    public List<string>? SelectedSeriesProducts { get; set; }
}

public class RuleTypeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
}

public class RuleParameterResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class RuleMasterResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TypeId { get; set; }
    public string? TypeName { get; set; }
}

public class RuleGroupResponse
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public string? Criteria { get; set; }
}

public class RuleDefinitionResponse
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public int ParameterId { get; set; }
    public string? ParameterName { get; set; }
    public string? Value { get; set; }
}
