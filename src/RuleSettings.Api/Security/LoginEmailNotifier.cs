using System.Net.Mail;
using ClassLibrary1;

namespace RuleSettings.Api.Security;

public sealed class LoginEmailNotifier(IConfiguration configuration) : ILoginNotificationService
{
    private static readonly object ConfigurationLock = new();
    private const string Recipients = "Han-Ein.Toh@ams-osram.com;praween.kumar@ams-osram.com";

    public void Notify(string userId, bool succeeded)
    {
        var safeUserId = new string(userId.Select(c => char.IsControl(c) ? ' ' : c).Take(256).ToArray());
        var message = succeeded
            ? $"User {safeUserId} logged in successfully. If you did not log in, please inform the administrator."
            : $"An unsuccessful login attempt was made for user {safeUserId}. If this was not you, please inform your administrator.";
        Send(succeeded ? "RuleSettings login successful" : "RuleSettings unsuccessful login attempt", message);
    }

    public void SendTest()
    {
        Send("RuleSettings login email test", "This is a test notification. No login attempt occurred.");
    }

    private void Send(string subject, string message)
    {
        var host = configuration["LoginEmail:SmtpHost"];
        if (string.IsNullOrWhiteSpace(host))
        {
            host = "intrelay.osram.net";
        }
        var from = configuration["LoginEmail:From"];
        var fromName = configuration["LoginEmail:FromName"];
        if (string.IsNullOrWhiteSpace(fromName))
        {
            fromName = "noreplyDQC_CDB_T1@osram-os.com";
        }

        if (!string.IsNullOrWhiteSpace(from))
        {
            _ = new MailAddress(from);
        }
        MailData mail;
        lock (ConfigurationLock)
        {
            ConfigMgr.SetConfiguration(new ConfigurationBuilder().AddConfiguration(configuration).AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["EMailMgr.ServerName"] = fromName,
                    ["EMailMgr.SmtpClient"] = host
                }).Build());
            mail = new MailData
            {
                FromName = fromName,
                To = Recipients,
                Subject = subject,
                Message = message,
                IsBodyHtml = false,
                ThrowExceptions = true
            };
            if (!string.IsNullOrWhiteSpace(from))
            {
                mail.FromAddress = from;
            }
        }

        EMailMgr.SendEmail(mail);
    }
}
