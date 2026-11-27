using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public class UserGroupRoleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
}
