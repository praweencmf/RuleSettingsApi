using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RuleSettings.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "RuleSettings.Api";
    public string Audience { get; set; } = "RuleSettings.Client";
    public string Secret { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 30;

    public SymmetricSecurityKey SigningKey
    {
        get
        {
            if (Secret.Length < 32)
            {
                throw new InvalidOperationException("Jwt:Secret must be configured (>= 32 characters) via environment variable Jwt__Secret or user-secrets.");
            }

            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret));
        }
    }
}
