using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace RuleSettings.Api.Security;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public string UserId =>
        Principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? Principal?.FindFirstValue("sub") ?? string.Empty;

    public IReadOnlyCollection<string> Groups => Values(ClaimNames.Group);

    public IReadOnlyCollection<string> Roles => Values(ClaimNames.Role);

    public IReadOnlyCollection<string> MenuKeys => Values(ClaimNames.Menu);

    private string[] Values(string type) =>
        Principal?.FindAll(type).Select(c => c.Value).ToArray() ?? Array.Empty<string>();
}
