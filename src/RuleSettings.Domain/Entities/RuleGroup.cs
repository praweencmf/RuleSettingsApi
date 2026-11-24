namespace RuleSettings.Domain.Entities;

public class RuleGroup : Entity
{
    public int MasterId { get; set; }
    public string? Criteria { get; set; }
}
