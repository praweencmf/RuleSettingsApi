using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcRuleSettings.Dtos;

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
