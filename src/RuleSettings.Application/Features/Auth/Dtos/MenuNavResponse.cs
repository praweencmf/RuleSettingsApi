using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Auth.Dtos;

public class MenuNavResponse
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? PageUrl { get; set; }
    public int SequenceNumber { get; set; }
    public int ModuleId { get; set; }
    public string? ModuleName { get; set; }
}
