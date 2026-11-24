using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Auth.Dtos;

public class LoginRequest
{
    [Required] public string UserId { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}
