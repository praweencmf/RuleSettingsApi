using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.Auth.Dtos;

public class MeResponse
{
    public string UserId { get; set; } = string.Empty;
    public List<string> Groups { get; set; } = new();
    public List<string> Roles { get; set; } = new();
    public List<MenuNavResponse> Menus { get; set; } = new();
}
