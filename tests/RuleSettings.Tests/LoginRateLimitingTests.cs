using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RuleSettings.Api.Security;

namespace RuleSettings.Tests;

[Collection("API host")]
public class LoginRateLimitingTests
{
    [Fact]
    public async Task SixthLoginIsThrottledWithoutThrottlingAnotherIpOrHealth()
    {
        var auth = new StubAuthService();
        var notifications = new CountingNotifications();
        using var factory = new WebApplicationFactory<AuthController>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["Jwt:Secret"] = new string('x', 32) }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(auth);
                services.RemoveAll<ILoginNotificationService>();
                services.AddSingleton<ILoginNotificationService>(notifications);
            });
        });
        using var client = factory.CreateClient();
        var login = new LoginRequest { UserId = "test-user", Password = "test-password" };

        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var allowed = await client.PostAsJsonAsync("/api/auth/login", login);
            Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        }

        using var rejected = await client.PostAsJsonAsync("/api/auth/login", login);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.Equal("application/problem+json", rejected.Content.Headers.ContentType?.MediaType);
        Assert.InRange(rejected.Headers.RetryAfter?.Delta?.TotalSeconds ?? 0, 1, 60);
        var problem = await rejected.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(429, problem?.Status);
        Assert.Equal(5, auth.LoginCalls);
        Assert.Equal(5, notifications.Count);

        using var body = new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(login));
        var otherIp = await factory.Server.SendAsync(context =>
        {
            context.Connection.RemoteIpAddress = IPAddress.Parse("192.0.2.1");
            context.Request.Method = HttpMethods.Post;
            context.Request.Path = "/api/auth/login";
            context.Request.ContentType = "application/json";
            context.Request.Body = body;
        });
        Assert.Equal(StatusCodes.Status200OK, otherIp.Response.StatusCode);

        using var health = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
    }

    private sealed class CountingNotifications : ILoginNotificationService
    {
        public int Count { get; private set; }
        public void Notify(string userId, bool succeeded) => Count++;
    }

    private sealed class StubAuthService : IAuthService
    {
        public int LoginCalls { get; private set; }

        public Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            LoginCalls++;
            return Task.FromResult(new LoginResponse { UserId = request.UserId });
        }

        public Task<MeResponse> GetMeAsync() => throw new NotSupportedException();
    }
}
