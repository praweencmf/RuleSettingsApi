using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace RuleSettings.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ILoginNotificationService _notifications;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService auth, ILoginNotificationService notifications, ILogger<AuthController> logger)
    {
        _auth = auth;
        _notifications = notifications;
        _logger = logger;
    }

    /// <summary>Authenticates a user and returns a login token.</summary>
    /// <param name="request">The user credentials.</param>
    /// <returns>The authenticated user's login response.</returns>
    /// <author>Praween Kumar</author>
    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting(LoginRateLimiting.PolicyName)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests, "application/problem+json")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        LoginResponse response;
        try
        {
            response = await _auth.LoginAsync(request);
        }
        catch (UnauthorizedException)
        {
            //Notify(request.UserId, succeeded: false);
            throw;
        }

        //Notify(response.UserId, succeeded: true);
        return response;
    }

    private void Notify(string userId, bool succeeded)
    {
        try
        {
            _notifications.Notify(userId, succeeded);
        }
        catch (Exception ex)
        {
            _logger.LogError("Login email notification failed with {ExceptionType}.", ex.GetType().Name);
        }
    }

    /// <summary>Gets the current authenticated user's profile.</summary>
    /// <returns>The current user's profile and navigation details.</returns>
    /// <author>Praween Kumar</author>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<MeResponse>> Me() => await _auth.GetMeAsync();
}
