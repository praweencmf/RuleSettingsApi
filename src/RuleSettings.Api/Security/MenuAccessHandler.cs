using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace RuleSettings.Api.Security;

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
