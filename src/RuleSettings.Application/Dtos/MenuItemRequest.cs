using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public class MenuItemRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required, Range(0, 999)] public int? SequenceNumber { get; set; }
    [Range(1, int.MaxValue)] public int ModuleId { get; set; }
    [Required, StringLength(200)] public string? PageUrl { get; set; }
}
