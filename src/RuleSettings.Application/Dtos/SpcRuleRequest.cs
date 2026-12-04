using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public class SpcRuleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;

    [Required, RegularExpression("^(SPC_GROUP|SPC_REFERENCE)$", ErrorMessage = "CheckType must be SPC_GROUP or SPC_REFERENCE.")]
    public string CheckType { get; set; } = string.Empty;

    [Required] public string Facility { get; set; } = string.Empty;
    [Required] public string ProdLevel { get; set; } = string.Empty;
    [Required, Range(0, 99)] public required int CheckFreq { get; set; }
    [Required, RegularExpression("^(AND|OR)$")] public string? Criteria { get; set; }

    // SPC_GROUP: one rule group per product.
    public List<string> Products { get; set; } = new();

    // SPC_REFERENCE: a single product checked against its series products.
    public string? Product { get; set; }
    public List<string> SeriesProducts { get; set; } = new();
}
