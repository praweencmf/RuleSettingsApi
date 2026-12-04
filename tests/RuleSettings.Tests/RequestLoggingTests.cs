using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RuleSettings.Api.Security;

namespace RuleSettings.Tests;

[Collection("API host")]
public class RequestLoggingTests
{
    [Fact]
    public async Task FileContainsFinalStatusAndTraceIdWithoutSensitiveRequestOrExceptionData()
    {
        var logDirectory = Directory.CreateTempSubdirectory("rulesettings-test-");
        try
        {
            string? traceId;
            using (var factory = new WebApplicationFactory<AuthController>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Jwt:Secret"] = new string('x', 32),
                        ["Logging:Directory"] = logDirectory.FullName
                    }));
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IAuthService>();
                    services.AddSingleton<IAuthService, FailingAuthService>();
                    services.RemoveAll<ILoginNotificationService>();
                    services.AddSingleton<ILoginNotificationService, NoEmail>();
                });
            }))
            {
                using var client = factory.CreateClient();
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "Bearer header-marker");
                using var response = await client.PostAsJsonAsync("/api/auth/login?value=query-marker",
                    new LoginRequest { UserId = "test-user", Password = "password-marker" });
                Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
                var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
                traceId = Assert.IsType<string>(problem?.Extensions["traceId"]?.ToString());
                using var health = await client.GetAsync("/health");
                Assert.Equal(HttpStatusCode.OK, health.StatusCode);
            }

            var log = File.ReadAllText(Assert.Single(logDirectory.GetFiles("rulesettings-error-*.log")).FullName);
            var info = File.ReadAllText(Assert.Single(logDirectory.GetFiles("rulesettings-info-*.log")).FullName);
            Assert.Contains("HTTP GET /health responded 200", info);
            Assert.Contains("HTTP POST api/auth/login responded 500", log);
            Assert.Contains($"Request failed with InvalidOperationException (traceId {traceId})", log);
            Assert.Contains($"(traceId {traceId}, userId null)", log);
            Assert.DoesNotContain("header-marker", log);
            Assert.DoesNotContain("query-marker", log);
            Assert.DoesNotContain("password-marker", log);
            Assert.DoesNotContain("exception-marker", log);
            Assert.DoesNotContain("password-marker", info);
            Assert.DoesNotContain("header-marker", info);
        }
        finally
        {
            logDirectory.Delete(recursive: true);
        }
    }

    private sealed class FailingAuthService : IAuthService
    {
        public Task<LoginResponse> LoginAsync(LoginRequest request) =>
            throw new InvalidOperationException("exception-marker");

        public Task<MeResponse> GetMeAsync() => throw new NotSupportedException();
    }

    private sealed class NoEmail : ILoginNotificationService
    {
        public void Notify(string userId, bool succeeded) => throw new InvalidOperationException("Unexpected notification");
    }
}
