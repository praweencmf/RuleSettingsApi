using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace RuleSettings.Api.Security;

public class MenuAccessRequirement : IAuthorizationRequirement
{
    public MenuAccessRequirement(string menuKey)
    {
        MenuKey = menuKey;
    }

    public string MenuKey { get; }
}
