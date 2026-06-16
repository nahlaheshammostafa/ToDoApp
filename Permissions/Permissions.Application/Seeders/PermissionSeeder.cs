using Microsoft.Extensions.DependencyInjection;
using Permissions.Core.Abstractions;

namespace Permissions.Application.Seeders;

public static class PermissionSeeder
{
    /// <summary>
    /// Syncs the Permissions table with all permissions defined in registered IPermissionGroup implementations.
    /// Adds missing permissions and removes obsolete ones (including their role assignments).
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IPermissionRepository>();
        var groups = scope.ServiceProvider.GetServices<IPermissionGroup>();

        var validNames = groups
            .SelectMany(g => g.GetAll().Select(p => p.Name))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        await repository.SyncPermissionsAsync(validNames);
    }

    /// <summary>
    /// Grants every defined permission to the specified role (default: SuperAdmin).
    /// Safe to call multiple times — skips permissions already assigned.
    /// </summary>
    public static async Task SeedAdminRoleAsync(
        IServiceProvider serviceProvider,
        string adminRoleName = "SuperAdmin")
    {
        using var scope = serviceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IPermissionRepository>();
        var groups = scope.ServiceProvider.GetServices<IPermissionGroup>();

        var allNames = groups
            .SelectMany(g => g.GetAll().Select(p => p.Name))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        await repository.GrantAllPermissionsToRoleAsync(adminRoleName, allNames);
    }
}
