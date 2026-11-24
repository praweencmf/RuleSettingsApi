using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Common;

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

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public TokenResult CreateToken(TokenRequest request)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, request.UserId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(request.Groups.Select(g => new Claim(ClaimNames.Group, g)));
        claims.AddRange(request.Roles.Select(r => new Claim(ClaimNames.Role, r)));
        claims.AddRange(request.MenuKeys.Select(m => new Claim(ClaimNames.Menu, m)));

        var expires = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes);
        var token = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            expires: expires,
            signingCredentials: new SigningCredentials(_options.SigningKey, SecurityAlgorithms.HmacSha256));

        return new TokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
