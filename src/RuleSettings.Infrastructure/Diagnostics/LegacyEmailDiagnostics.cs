using Microsoft.Extensions.Configuration;

namespace RuleSettings.Infrastructure.Diagnostics;

public static class LegacyEmailDiagnostics
{
    public static void SendTestEmail(IConfiguration configuration)
    {
        var recipient = GetRequiredSetting(configuration, "EmailTest:To");
        ConfigMgr.SetConfiguration(new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["EMailMgr.ServerName"] = "RuleSettings API",
                ["EMailMgr.SmtpClient"] = GetRequiredSetting(configuration, "EmailTest:SmtpHost")
            }).Build());

        EMailMgr.SendEmail(new MailData
        {
            FromAddress = GetRequiredSetting(configuration, "EmailTest:From"),
            To = recipient,
            Subject = "RuleSettings API SMTP test",
            Message = "This is a test message from RuleSettings API.",
            ThrowExceptions = true
        });
    }

    private static string GetRequiredSetting(IConfiguration configuration, string key) =>
        configuration[key] is { } value && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException($"{key} must be configured to send a test email.");
}
