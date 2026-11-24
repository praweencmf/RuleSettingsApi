namespace RuleSettings.Domain.Entities;

public class RuleMaster : Entity
{
    public string Name { get; set; } = string.Empty;
    public int TypeId { get; set; }
}
