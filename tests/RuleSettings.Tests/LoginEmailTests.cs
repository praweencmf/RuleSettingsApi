using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using RuleSettings.Api.Security;

namespace RuleSettings.Tests;

[Collection("API host")]
public class LoginEmailTests
{
    [Fact]
    public async Task LoginNotifiesOnceForSuccessAndRejectedCredentialsButNotInfrastructureErrors()
    {
        var auth = new StubAuthService();
        var notifications = new RecordingNotifications();
        var logger = new RecordingLogger<AuthController>();
        var controller = new AuthController(auth, notifications, logger);
        var request = new LoginRequest { UserId = "test-user", Password = "password-marker" };

        var response = await controller.Login(request);
        Assert.Equal("test-user", response.Value!.UserId);
        Assert.Equal(("test-user", true), Assert.Single(notifications.Calls));

        notifications.Calls.Clear();
        auth.Error = new UnauthorizedException("rejected");
        await Assert.ThrowsAsync<UnauthorizedException>(() => controller.Login(request));
        Assert.Equal(("test-user", false), Assert.Single(notifications.Calls));

        notifications.Calls.Clear();
        auth.Error = new InvalidOperationException("database failure");
        await Assert.ThrowsAsync<InvalidOperationException>(() => controller.Login(request));
        Assert.Empty(notifications.Calls);
    }

    [Fact]
    public async Task MailFailureIsLoggedWithoutChangingLoginOutcome()
    {
        var auth = new StubAuthService();
        var notifications = new RecordingNotifications { Throw = true };
        var logger = new RecordingLogger<AuthController>();
        var controller = new AuthController(auth, notifications, logger);
        var request = new LoginRequest { UserId = "test-user", Password = "password-marker" };

        var response = await controller.Login(request);
        Assert.Equal("test-user", response.Value!.UserId);
        Assert.Contains("Login email notification failed with InvalidOperationException.", logger.Messages);
        Assert.DoesNotContain(logger.Messages, message => message.Contains("secret-marker"));

        auth.Error = new UnauthorizedException("rejected");
        await Assert.ThrowsAsync<UnauthorizedException>(() => controller.Login(request));
        Assert.Equal(2, logger.Messages.Count);
    }

    [Fact]
    public async Task SharedLibrarySendsBothOutcomesToFixedRecipientsEvenWhenOldFlagIsFalse()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 25);
        listener.Start();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var capture = CaptureMessagesAsync(listener, 2, timeout.Token);
        var auth = new StubAuthService();
        using var factory = new WebApplicationFactory<AuthController>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = new string('x', 32),
                ["LoginEmail:Enabled"] = "false",
                ["LoginEmail:SmtpHost"] = "127.0.0.1",
                ["LoginEmail:From"] = "sender@example.invalid",
                ["LoginEmail:To"] = "first@example.invalid;second@example.invalid"
            }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(auth);
            });
        });
        Assert.Equal("127.0.0.1", factory.Services.GetRequiredService<IConfiguration>()["LoginEmail:SmtpHost"]);
        using var client = factory.CreateClient();
        var request = new LoginRequest { UserId = "test-user", Password = "password-marker" };
        using var success = await client.PostAsJsonAsync("/api/auth/login", request);
        Assert.Equal(HttpStatusCode.OK, success.StatusCode);
        auth.Error = new UnauthorizedException("rejected");
        using var rejected = await client.PostAsJsonAsync("/api/auth/login", request);
        Assert.Equal(HttpStatusCode.Unauthorized, rejected.StatusCode);
        var messages = await capture;

        Assert.Equal(2, messages.Count);
        foreach (var message in messages)
        {
            var recipients = message.Commands.Where(x => x.StartsWith("RCPT TO:", StringComparison.OrdinalIgnoreCase)).ToList();
            Assert.Equal(2, recipients.Count);
            Assert.Contains(recipients, x => x.Contains("Han-Ein.Toh@ams-osram.com", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(recipients, x => x.Contains("praween.kumar@ams-osram.com", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(message.Commands, x => x.Contains("sender@example.invalid", StringComparison.OrdinalIgnoreCase));
            Assert.Contains("test-user", message.Body);
            Assert.DoesNotContain("password-marker", message.Body);
        }
        Assert.Contains("logged in successfully", messages[0].Body);
        Assert.Contains("If you did not log in, please inform the administrator.", messages[0].Body);
        Assert.Contains("unsuccessful login attempt", messages[1].Body);
        Assert.Contains("inform your administrator", messages[1].Body);
    }

    [Fact]
    public async Task TestEmailUsesLegacySenderAndDoesNotClaimALogin()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 25);
        listener.Start();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var capture = CaptureMessagesAsync(listener, 1, timeout.Token);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["LoginEmail:SmtpHost"] = "127.0.0.1",
            ["LoginEmail:FromName"] = "Legacy notification"
        }).Build();

        await Task.Run(() => new LoginEmailNotifier(config).SendTest());
        var message = Assert.Single(await capture);
        Assert.Contains(message.Commands, x => x.StartsWith("MAIL FROM:", StringComparison.OrdinalIgnoreCase)
            && x.Contains($"{Environment.MachineName.ToLowerInvariant()}@osram-os.com", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(message.Commands, x => x.Contains("Han-Ein.Toh@ams-osram.com", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(message.Commands, x => x.Contains("praween.kumar@ams-osram.com", StringComparison.OrdinalIgnoreCase));
        Assert.Equal("This is a test notification. No login attempt occurred.", message.Body.Trim());
    }

    private static async Task<List<(List<string> Commands, string Body)>> CaptureMessagesAsync(
        TcpListener listener, int count, CancellationToken cancellationToken)
    {
        var messages = new List<(List<string>, string)>();
        while (messages.Count < count)
        {
            using var client = await listener.AcceptTcpClientAsync(cancellationToken);
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
            using var writer = new StreamWriter(stream, Encoding.ASCII, leaveOpen: true) { NewLine = "\r\n", AutoFlush = true };
            await writer.WriteLineAsync("220 localhost test");
            var commands = new List<string>();
            string? line;
            while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
            {
                commands.Add(line);
                if (line.StartsWith("DATA", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("354 send message");
                    var data = new List<string>();
                    while ((line = await reader.ReadLineAsync(cancellationToken)) is not null && line != ".")
                    {
                        data.Add(line);
                    }
                    var separator = data.IndexOf(string.Empty);
                    var body = string.Join("", data.Skip(separator + 1));
                    if (data.Take(separator).Any(x => x.Equals("Content-Transfer-Encoding: base64", StringComparison.OrdinalIgnoreCase)))
                    {
                        body = Encoding.UTF8.GetString(Convert.FromBase64String(body));
                    }
                    messages.Add((commands, body));
                    await writer.WriteLineAsync("250 accepted");
                }
                else if (line.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("221 bye");
                    break;
                }
                else
                {
                    await writer.WriteLineAsync("250 OK");
                }
            }
        }
        return messages;
    }

    private sealed class StubAuthService : IAuthService
    {
        public Exception? Error { get; set; }
        public Task<LoginResponse> LoginAsync(LoginRequest request) =>
            Error is null ? Task.FromResult(new LoginResponse { UserId = request.UserId }) : Task.FromException<LoginResponse>(Error);
        public Task<MeResponse> GetMeAsync() => throw new NotSupportedException();
    }

    private sealed class RecordingNotifications : ILoginNotificationService
    {
        public List<(string UserId, bool Succeeded)> Calls { get; } = [];
        public bool Throw { get; set; }
        public void Notify(string userId, bool succeeded)
        {
            Calls.Add((userId, succeeded));
            if (Throw) throw new InvalidOperationException("secret-marker");
        }
    }

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Messages.Add(formatter(state, exception));
    }
}
