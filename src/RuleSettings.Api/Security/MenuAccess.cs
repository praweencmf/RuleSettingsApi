using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Common;

namespace RuleSettings.Api.Security;

public class MenuAccessRequirement : IAuthorizationRequirement
{
    public MenuAccessRequirement(string menuKey)
    {
        MenuKey = menuKey;
    }

    public string MenuKey { get; }
}

// Page-level access: the token must carry a menu claim that exactly equals the requirement's key.
public class MenuAccessHandler : AuthorizationHandler<MenuAccessRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MenuAccessRequirement requirement)
    {
        if (context.User.HasClaim(ClaimNames.Menu, requirement.MenuKey))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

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
