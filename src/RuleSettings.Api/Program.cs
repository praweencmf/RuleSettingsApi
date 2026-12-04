using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Diagnostics;
using ClassLibrary1;
using log4net;
using log4net.Appender;
using log4net.Core;
using log4net.Filter;
using log4net.Layout;
using RuleSettings.Api;
using RuleSettings.Api.Swagger;
using RuleSettings.Infrastructure.Diagnostics;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

if (args is ["--test-email"])
{
    LegacyEmailDiagnostics.SendTestEmail(builder.Configuration);
    Console.WriteLine("The SMTP server accepted the test email.");
    return;
}

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));
builder.Services.AddApplication();
builder.Services.AddSingleton(builder.Configuration.GetSection(LoginOptions.SectionName).Get<LoginOptions>() ?? new LoginOptions());
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddSingleton<ILoginNotificationService, LoginEmailNotifier>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.MapInboundClaims = false);
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
    {
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Value.Issuer,
            ValidAudience = jwt.Value.Audience,
            IssuerSigningKey = jwt.Value.SigningKey,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "sub",
            RoleClaimType = ClaimNames.Role
        };
    });

builder.Services.AddSingleton<IAuthorizationHandler, MenuAccessHandler>();
builder.Services.AddAuthorization(options =>
{
    foreach (var key in MenuKeys.All)
    {
        options.AddPolicy(key, policy => policy.RequireAuthenticatedUser().AddRequirements(new MenuAccessRequirement(key)));
    }
});

builder.Services.AddHealthChecks();
builder.Services.AddLoginRateLimiting(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "RuleSettings API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Paste the JWT returned by POST /api/auth/login.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.OperationFilter<BearerSecurityOperationFilter>();
});

var app = builder.Build();

// Dev helper: dotnet run --project src/RuleSettings.Api -- --encrypt "<password>" prints the ENC: value.
var encryptIndex = Array.IndexOf(args, "--encrypt");
if (encryptIndex >= 0)
{
    var password = encryptIndex + 1 < args.Length ? args[encryptIndex + 1] : throw new ArgumentException("Usage: --encrypt <password>");
    Console.WriteLine(ConnectionStringResolver.Prefix + app.Services.GetRequiredService<ICryptoService>().Encrypt(password));
    return;
}

var logDirectory = Path.GetFullPath(app.Configuration["Logging:Directory"] ?? "logs", app.Environment.ContentRootPath);
Directory.CreateDirectory(logDirectory);
var layout = new PatternLayout("%date %-5level %message%newline");
layout.ActivateOptions();
var infoAppender = CreateAppender(Path.Combine(logDirectory, "rulesettings-info-"), layout, Level.Debug, Level.Warn);
var errorAppender = CreateAppender(Path.Combine(logDirectory, "rulesettings-error-"), layout, Level.Error, Level.Fatal);
var logRepository = LogManager.GetRepository(typeof(Log4NetTraceListener).Assembly);
log4net.Config.BasicConfigurator.Configure(logRepository, infoAppender, errorAppender);
var traceListener = new Log4NetTraceListener();
void ConfigureTrace(object? sender, InitializingTraceSourceEventArgs args)
{
    if (args.TraceSource.Name is LogTraceNames.Info or LogTraceNames.Error)
    {
        args.TraceSource.Switch.Level = SourceLevels.Information;
        args.TraceSource.Listeners.Add(traceListener);
    }
}
TraceSource.Initializing += ConfigureTrace;
app.Lifetime.ApplicationStopped.Register(() =>
{
    TraceSource.Initializing -= ConfigureTrace;
    logRepository.Shutdown();
    traceListener.Dispose();
});

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(o => o.EnablePersistAuthorization());
}

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();

static RollingFileAppender CreateAppender(string file, PatternLayout layout, Level min, Level max)
{
    var errorHandler = new LogFileErrorHandler();
    var appender = new RollingFileAppender
    {
        File = file,
        AppendToFile = true,
        StaticLogFileName = false,
        RollingStyle = RollingFileAppender.RollingMode.Composite,
        DatePattern = "yyyyMMdd'.log'",
        MaximumFileSize = "10MB",
        MaxSizeRollBackups = -1,
        ImmediateFlush = true,
        LockingModel = new FileAppender.MinimalLock(),
        ErrorHandler = errorHandler,
        Layout = layout
    };
    appender.AddFilter(new LevelRangeFilter { LevelMin = min, LevelMax = max, AcceptOnMatch = true });
    appender.AddFilter(new DenyAllFilter());
    appender.ActivateOptions();
    if (errorHandler.Failed)
    {
        throw new InvalidOperationException("Failed to initialize the log file appender; check log directory permissions.");
    }
    return appender;
}

internal sealed class LogFileErrorHandler : IErrorHandler
{
    public bool Failed { get; private set; }

    public void Error(string message) => Report();
    public void Error(string message, Exception e) => Report();
    public void Error(string message, Exception? e, ErrorCode errorCode) => Report();

    private void Report()
    {
        Failed = true;
        Console.Error.WriteLine("Failed to write a ClassLibrary1 log file; check log directory permissions and disk space.");
    }
}
