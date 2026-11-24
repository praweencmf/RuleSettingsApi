namespace RuleSettings.Infrastructure.Repositories.Auth;

public class AuthRepository : IAuthRepository
{
    private readonly IOracleExecutor _db;

    public AuthRepository(IOracleExecutor db)
    {
        _db = db;
    }

    // sp_validate_user_login raises ORA-20000..20999 for rejected credentials.
    public async Task ValidateLoginAsync(string userId, string password, string terminal, string appName, string appVersion)
    {
        try
        {
            await _db.ExecuteAsync("PKG_USER_LOG_IN.sp_validate_user_login", ("userId_i", userId), ("password_i", password),
                ("terminal_i", terminal), ("appname_i", appName), ("appversion_i", appVersion));
        }
        catch (DatabaseException ex) when (ex.ErrorNumber is >= 20000 and <= 20999)
        {
            throw new UnauthorizedException(ex.Message);
        }
    }

    public Task<List<UserGroupLogin>> GetUserGroupsAsync(string userId) =>
        _db.QueryAsync("PKG_USER_LOG_IN.sp_get_user_group_by_fac",
            row => new UserGroupLogin(row.Get<string>("SUS_NAME") ?? userId, row.Get<string>("SGR_NAME") ?? string.Empty),
            ("userId_i", userId));
}
