using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.UserGroupRoles.Dtos;

public class UserGroupRoleResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
