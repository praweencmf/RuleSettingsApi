using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.MenuItems.Dtos;

public class MenuItemRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    [Range(1, int.MaxValue)] public int ModuleId { get; set; }
    [StringLength(200)] public string? PageUrl { get; set; }
}
