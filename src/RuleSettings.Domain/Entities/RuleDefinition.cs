namespace RuleSettings.Domain.Entities;

public class RuleDefinition : Entity
{
    public int GroupId { get; set; }
    public int ParameterId { get; set; }
    public string? Value { get; set; }
}
