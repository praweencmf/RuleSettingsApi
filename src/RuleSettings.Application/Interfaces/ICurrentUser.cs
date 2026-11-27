namespace RuleSettings.Application.Interfaces;

public interface ICurrentUser
{
    string UserId { get; }
    IReadOnlyCollection<string> Groups { get; }
    IReadOnlyCollection<string> Roles { get; }
    IReadOnlyCollection<string> MenuKeys { get; }
}
