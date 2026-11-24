namespace RuleSettings.Application.Common.Abstractions;

public interface IJwtTokenService
{
    TokenResult CreateToken(TokenRequest request);
}
