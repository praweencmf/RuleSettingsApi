using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.MenuItems.Dtos;

public class MenuItemResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public int ModuleId { get; set; }
    public string? ModuleName { get; set; }
    public string? PageUrl { get; set; }
}
