using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.MenuRoles.Dtos;

public class MenuRoleRequest
{
    [Range(1, int.MaxValue)] public int RoleId { get; set; }
    [Required] public List<int> MenuItemIds { get; set; } = new();
}
