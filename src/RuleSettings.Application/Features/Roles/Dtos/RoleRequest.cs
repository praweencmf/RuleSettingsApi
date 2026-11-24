using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Roles.Dtos;

public class RoleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
}
