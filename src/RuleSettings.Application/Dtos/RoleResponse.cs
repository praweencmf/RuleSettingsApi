using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public class RoleResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
