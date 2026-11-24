namespace RuleSettings.Application.Features.Auth.Interfaces;

public interface IAuthRepository
{
    // Calls PKG_USER_LOG_IN.sp_validate_user_login; throws UnauthorizedException when rejected.
    Task ValidateLoginAsync(string userId, string password, string terminal, string appName, string appVersion);
    Task<List<UserGroupLogin>> GetUserGroupsAsync(string userId);
}
