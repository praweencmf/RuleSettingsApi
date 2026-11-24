namespace RuleSettings.Application.Common.Abstractions;

public interface ICurrentUser
{
    string UserId { get; }
    IReadOnlyCollection<string> Groups { get; }
    IReadOnlyCollection<string> Roles { get; }
    IReadOnlyCollection<string> MenuKeys { get; }
}
