namespace RuleSettings.Application.Common.Abstractions;

public record TokenResult(string Token, DateTime ExpiresAtUtc);
