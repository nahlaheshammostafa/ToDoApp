using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Permissions.Application.Handlers;
using Permissions.Application.Services;
using Permissions.Core.Abstractions;
using Permissions.Core.Requirements;
using System.Reflection;

namespace Permissions.Application.Extensions;

public static class PermissionExtensions
{
    /// <summary>
    /// Registers the permission system and discovers permission groups from the supplied assemblies.
    /// Call with the assembly that contains your IPermissionGroup implementations:
    ///   services.AddPermissions(typeof(MyGroup).Assembly);
    /// </summary>
    public static IServiceCollection AddPermissions(
        this IServiceCollection services,
        params Assembly[] permissionGroupAssemblies)
    {
        var groups = permissionGroupAssemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => typeof(IPermissionGroup).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
            .Select(t => (IPermissionGroup)Activator.CreateInstance(t)!)
            .ToList();

        // Register each group instance for IEnumerable<IPermissionGroup> injection (used by seeder)
        foreach (var group in groups)
            services.AddSingleton<IPermissionGroup>(group);

        // Build all policies in one AddAuthorization call
        var allPermissions = groups.SelectMany(g => g.Permissions).Distinct().ToList();

        services.AddAuthorizationCore(options =>
        {
            foreach (var permission in allPermissions)
                options.AddPolicy(permission, policy =>
                    policy.Requirements.Add(new PermissionRequirement(permission)));
        });

        // Core permission services
        services.AddTransient<IPermissionChecker, DbPermissionChecker>();
        services.AddTransient<IPermissionAppService, PermissionAppService>();
        services.AddTransient<IUserPermissionAppService, UserPermissionAppService>();
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();
        services.AddScoped<IPermissionStore, CircuitPermissionStore>();
        services.AddSingleton<IPermissionCacheVersion, PermissionCacheVersion>();

        return services;
    }
}
