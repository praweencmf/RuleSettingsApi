using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace RuleSettings.Api.Security;

internal static class LoginRateLimiting
{
    public const string PolicyName = "login";

    public static void AddLoginRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue("RateLimiting:Login:PermitLimit", 5);
        var windowSeconds = configuration.GetValue("RateLimiting:Login:WindowSeconds", 60);
        if (permitLimit <= 0 || windowSeconds <= 0)
        {
            throw new InvalidOperationException("RateLimiting:Login:PermitLimit and WindowSeconds must be positive.");
        }

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(PolicyName, context =>
            {
                var address = context.Connection.RemoteIpAddress;
                if (address?.IsIPv4MappedToIPv6 == true)
                {
                    address = address.MapToIPv4();
                }

                return RateLimitPartition.GetFixedWindowLimiter(address?.ToString() ?? "unknown", _ => new()
                {
                    PermitLimit = permitLimit,
                    Window = TimeSpan.FromSeconds(windowSeconds),
                    QueueLimit = 0
                });
            });

            options.OnRejected = async (rejection, cancellationToken) =>
            {
                var response = rejection.HttpContext.Response;
                if (rejection.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    response.Headers.RetryAfter = Math.Max(1, Math.Ceiling(retryAfter.TotalSeconds))
                        .ToString(CultureInfo.InvariantCulture);
                }

                await response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = "Too Many Requests",
                    Detail = "Too many login attempts. Try again later.",
                    Instance = rejection.HttpContext.Request.Path
                }, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
            };
        });
    }
}
