using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcLookups.Dtos;

public class RuleMasterResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TypeId { get; set; }
    public string? TypeName { get; set; }
}
