using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public class RuleTypeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
}
