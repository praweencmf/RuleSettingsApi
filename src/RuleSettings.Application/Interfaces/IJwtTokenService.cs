namespace RuleSettings.Application.Interfaces;

public interface IJwtTokenService
{
    TokenResult CreateToken(TokenRequest request);
}
