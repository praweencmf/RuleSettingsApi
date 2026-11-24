namespace RuleSettings.Application.Common.Abstractions;

public record TokenRequest(
    string UserId,
    IReadOnlyCollection<string> Groups,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> MenuKeys);
