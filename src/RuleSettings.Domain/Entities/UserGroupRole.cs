namespace RuleSettings.Domain.Entities;

public class UserGroupRole : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
