namespace RuleSettings.Api.Security;

public interface ILoginNotificationService
{
    void Notify(string userId, bool succeeded);
}
