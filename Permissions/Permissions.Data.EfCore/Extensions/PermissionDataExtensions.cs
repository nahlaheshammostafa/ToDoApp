using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Permissions.Core.Abstractions;
using Permissions.Data.EfCore.Configurations;
using Permissions.Data.EfCore.DbContext;
using Permissions.Data.EfCore.Repositories;

namespace Permissions.Data.EfCore.Extensions;

public static class PermissionDataExtensions
{
    /// <summary>
    /// Registers the EF Core permission repository.
    /// The consuming project must:
    ///   1. Have its DbContext implement IPermissionDbContext
    ///   2. Register: services.AddScoped&lt;IPermissionDbContext&gt;(sp => sp.GetRequiredService&lt;YourDbContext&gt;())
    ///   3. Call builder.ApplyPermissionEntityConfigurations() in OnModelCreating
    /// </summary>
    public static IServiceCollection AddPermissionEfStore(this IServiceCollection services)
    {
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        return services;
    }

    /// <summary>
    /// Applies the three EF entity configurations for Permission, UserPermission, and RolePermission.
    /// Call this inside your DbContext.OnModelCreating:
    ///   builder.ApplyPermissionEntityConfigurations();
    /// </summary>
    public static ModelBuilder ApplyPermissionEntityConfigurations(this ModelBuilder builder)
    {
        builder.ApplyConfiguration(new PermissionConfiguration());
        builder.ApplyConfiguration(new UserPermissionConfiguration());
        builder.ApplyConfiguration(new RolePermissionConfiguration());
        return builder;
    }
}
