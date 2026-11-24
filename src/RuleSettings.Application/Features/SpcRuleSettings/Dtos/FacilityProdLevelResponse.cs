using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcRuleSettings.Dtos;

public class FacilityProdLevelResponse
{
    public List<string> Facilities { get; set; } = new();
    public List<string> ProdLevels { get; set; } = new();
}
