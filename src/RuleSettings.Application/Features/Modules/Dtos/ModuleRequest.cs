using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Modules.Dtos;

public class ModuleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    [StringLength(200)] public string? PageUrl { get; set; }
    [StringLength(4000)] public string? MenuTableQuery { get; set; }
}
