using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Modules.Dtos;

public class ModuleResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public string? PageUrl { get; set; }
    public string? MenuTableQuery { get; set; }
}
