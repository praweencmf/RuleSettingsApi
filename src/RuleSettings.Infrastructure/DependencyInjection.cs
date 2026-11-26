using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RuleSettings.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.Secret.Length >= 32,
                "Jwt:Secret must be configured (>= 32 characters). Run: dotnet user-secrets set Jwt:Secret \"<random 32+ chars>\" --project src/RuleSettings.Api (or set env var Jwt__Secret).")
            .ValidateOnStart();
        services.AddSingleton<ICryptoService, CryptoService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        // Resolved lazily so a missing key/placeholder password only fails when the database is first used.
        string ResolveConnectionString(IServiceProvider sp)
        {
            var raw = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");
            return ConnectionStringResolver.Resolve(raw, sp.GetRequiredService<ICryptoService>());
        }

        // Database:Provider = ClassLibrary (default, shared ClassLibrary1 as the legacy DAL) | Native (Oracle driver directly).
        var provider = configuration["Database:Provider"] ?? "ClassLibrary";
        if (provider.Equals("Native", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<OracleExecutor>(sp => new OracleExecutor(() => ResolveConnectionString(sp)));
            services.AddScoped<IOracleExecutor>(sp => sp.GetRequiredService<OracleExecutor>());
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<OracleExecutor>());
        }
        else
        {
            services.AddScoped<ClassLibraryOracleExecutor>(sp => new ClassLibraryOracleExecutor(() => ResolveConnectionString(sp)));
            services.AddScoped<IOracleExecutor>(sp => sp.GetRequiredService<ClassLibraryOracleExecutor>());
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ClassLibraryOracleExecutor>());
        }

        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IModuleRepository, ModuleRepository>();
        services.AddScoped<IMenuItemRepository, MenuItemRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserGroupRoleRepository, UserGroupRoleRepository>();
        services.AddScoped<IMenuRoleRepository, MenuRoleRepository>();
        services.AddScoped<IUserGroupMenuRoleRepository, UserGroupMenuRoleRepository>();
        services.AddScoped<IRuleTypeRepository, RuleTypeRepository>();
        services.AddScoped<IRuleParameterRepository, RuleParameterRepository>();
        services.AddScoped<IRuleMasterRepository, RuleMasterRepository>();
        services.AddScoped<IRuleGroupRepository, RuleGroupRepository>();
        services.AddScoped<IRuleDefinitionRepository, RuleDefinitionRepository>();
        services.AddScoped<IProtosDataRepository, ProtosDataRepository>();
        return services;
    }
}
