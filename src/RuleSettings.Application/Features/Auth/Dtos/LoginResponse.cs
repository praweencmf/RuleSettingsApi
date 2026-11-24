using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Auth.Dtos;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public string UserId { get; set; } = string.Empty;
    public List<string> Groups { get; set; } = new();
    public List<string> Roles { get; set; } = new();
    public List<string> Menus { get; set; } = new();
}
