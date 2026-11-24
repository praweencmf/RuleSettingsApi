namespace RuleSettings.Application.Abstractions;

public interface ICurrentUser
{
    string UserId { get; }
    IReadOnlyCollection<string> Groups { get; }
    IReadOnlyCollection<string> Roles { get; }
    IReadOnlyCollection<string> MenuKeys { get; }
}

public interface ICryptoService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
}

public record TokenRequest(
    string UserId,
    IReadOnlyCollection<string> Groups,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> MenuKeys);

public record TokenResult(string Token, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    TokenResult CreateToken(TokenRequest request);
}

public interface IUnitOfWork
{
    // Runs the work in a single database transaction (commit on success, rollback on failure).
    Task ExecuteInTransactionAsync(Func<Task> work);
}
