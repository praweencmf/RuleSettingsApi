using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcRuleSettings.Dtos;

public class ProductResponse
{
    public string? Product { get; set; }
    public string? ProductType { get; set; }
    public string? ProductClass { get; set; }
    public string? ProductGroup { get; set; }
    public bool IsSelected { get; set; }
    public List<string>? SelectedSeriesProducts { get; set; }
}
