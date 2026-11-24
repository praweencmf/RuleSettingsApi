using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.UserGroupMenuRoles.Dtos;

public class UserGroupMenuRoleResponse : AuditResponse
{
    public int Id { get; set; }
    public int UserGroupId { get; set; }
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
}
