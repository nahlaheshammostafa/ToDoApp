using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Permissions.Core.Entities;

namespace Permissions.Data.EfCore.DbContext;

/// <summary>
/// Implement this interface on your existing IdentityDbContext to plug into the permission store.
/// Your DbContext must expose these DbSets and apply ApplyPermissionEntityConfigurations()
/// in OnModelCreating.
/// </summary>
public interface IPermissionDbContext
{
    DbSet<Permission> Permissions { get; }
    DbSet<UserPermission> UserPermissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<IdentityRole<Guid>> Roles { get; }
    DbSet<IdentityUserRole<Guid>> UserRoles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
