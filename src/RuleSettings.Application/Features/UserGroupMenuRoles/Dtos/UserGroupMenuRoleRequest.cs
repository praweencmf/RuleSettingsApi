using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.UserGroupMenuRoles.Dtos;

public class UserGroupMenuRoleRequest
{
    [Range(1, int.MaxValue)] public int UserGroupId { get; set; }
    [Required] public List<int> RoleIds { get; set; } = new();
}
