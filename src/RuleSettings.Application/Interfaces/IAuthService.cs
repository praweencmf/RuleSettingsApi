namespace RuleSettings.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<MeResponse> GetMeAsync();
}
