namespace RuleSettings.Domain.Entities;

public class Module : Entity
{
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public string? PageUrl { get; set; }
    public string? MenuTableQuery { get; set; }
}
