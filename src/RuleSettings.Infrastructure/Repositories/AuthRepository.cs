namespace RuleSettings.Infrastructure.Repositories;

public class AuthRepository : DbRepository, IAuthRepository
{
    public AuthRepository(DbSession session) : base(session)
    {
    }

    // sp_validate_user_login raises ORA-20000..20999 for rejected credentials.
    public Task ValidateLoginAsync(string userId, string password, string terminal, string appName, string appVersion)
    {
        var pars = new List<DbPar>
        {
            new DbParVarChar2("userId_i", userId),
            new DbParVarChar2("password_i", password),
            new DbParVarChar2("terminal_i", terminal),
            new DbParVarChar2("appname_i", appName),
            new DbParVarChar2("appversion_i", appVersion)
        };

        try
        {
            DbMgr.ExecProc("PKG_USER_LOG_IN.sp_validate_user_login", pars);
            LogMgr.Trace($"User {userId} login validated successfully.");
        }
        catch (Exception ex) when (DbErrors.Translate(ex) is DatabaseException { ErrorNumber: >= 20000 and <= 20999 } db)
        {
            throw new UnauthorizedException(db.Message);
        }

        return Task.CompletedTask;
    }

    public Task<List<UserGroupLogin>> GetUserGroupsAsync(string userId)
    {
        DbPar dbpar = new DbParVarChar2("userId_i", userId);
        var dv = DbMgr.ExecProcRetDataView("PKG_USER_LOG_IN.sp_get_user_group_by_fac", dbpar);
        return Task.FromResult(ToList(dv, row =>
            new UserGroupLogin(row.Get<string>("SUS_NAME") ?? userId, row.Get<string>("SGR_NAME") ?? string.Empty)));
    }
}
