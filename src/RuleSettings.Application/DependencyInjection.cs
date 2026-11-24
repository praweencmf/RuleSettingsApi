using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using RuleSettings.Application.Services;

namespace RuleSettings.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddMaps(Assembly.GetExecutingAssembly()));
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IModuleService, ModuleService>();
        services.AddScoped<IMenuItemService, MenuItemService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserGroupRoleService, UserGroupRoleService>();
        services.AddScoped<IMenuRoleService, MenuRoleService>();
        services.AddScoped<IUserGroupMenuRoleService, UserGroupMenuRoleService>();
        services.AddScoped<ISpcRuleService, SpcRuleService>();
        services.AddScoped<ISpcLookupService, SpcLookupService>();
        return services;
    }
}
