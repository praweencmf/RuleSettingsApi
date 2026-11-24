namespace RuleSettings.Domain.Entities;

public class RuleType : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
}
