using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.MenuRoles.Dtos;

public class MenuRoleResponse : AuditResponse
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int MenuItemId { get; set; }
    public string? MenuItemName { get; set; }
    public string? PageUrl { get; set; }
}
