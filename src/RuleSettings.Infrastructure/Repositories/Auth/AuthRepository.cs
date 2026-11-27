namespace RuleSettings.Infrastructure.Repositories.Auth;

public class AuthRepository : DbRepository, IAuthRepository
{
    public AuthRepository(DbSession session) : base(session)
    {
    }

    // sp_validate_user_login raises ORA-20000..20999 for rejected credentials.
    public async Task ValidateLoginAsync(string userId, string password, string terminal, string appName, string appVersion)
    {
        try
        {
            await ExecProcAsync("PKG_USER_LOG_IN.sp_validate_user_login", new DbParVarChar2("userId_i", userId), new DbParVarChar2("password_i", password),
                new DbParVarChar2("terminal_i", terminal), new DbParVarChar2("appname_i", appName), new DbParVarChar2("appversion_i", appVersion));
        }
        catch (DatabaseException ex) when (ex.ErrorNumber is >= 20000 and <= 20999)
        {
            throw new UnauthorizedException(ex.Message);
        }
    }

    public Task<List<UserGroupLogin>> GetUserGroupsAsync(string userId) =>
        ExecProcRetDataViewAsync("PKG_USER_LOG_IN.sp_get_user_group_by_fac",
            row => new UserGroupLogin(row.Get<string>("SUS_NAME") ?? userId, row.Get<string>("SGR_NAME") ?? string.Empty),
            new DbParVarChar2("userId_i", userId));
}
