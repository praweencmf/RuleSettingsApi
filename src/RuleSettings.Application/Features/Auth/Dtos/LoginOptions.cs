namespace RuleSettings.Application.Features.Auth.Dtos;

// Values passed to PKG_USER_LOG_IN.sp_validate_user_login; the legacy app sent an empty app version.
public class LoginOptions
{
    public const string SectionName = "Login";

    public string AppName { get; set; } = "RuleSettingsApp";
    public string AppVersion { get; set; } = string.Empty;
    public string? Terminal { get; set; }
}
