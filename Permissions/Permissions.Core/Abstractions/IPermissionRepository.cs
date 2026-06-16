using Permissions.Core.Entities;

namespace Permissions.Core.Abstractions;

public interface IPermissionRepository
{
    // Basic reads
    Task<IList<Permission>> GetAllAsync();
    Task<Permission?> GetByIdAsync(Guid id);

    // Permission checks
    Task<bool> HasPermissionAsync(Guid userId, string permissionName);
    Task<Dictionary<string, bool>> HasPermissionsAsync(Guid userId, params string[] permissions);

    // User-level permission overrides
    Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId);
    Task<List<Permission>> GetPermissionsByUserIdAsync(Guid userId);
    Task<UserPermission> GrantUserPermissionAsync(Guid userId, Permission permission);
    Task<List<UserPermission>> GrantUserPermissionsAsync(Guid userId, List<Permission> permissions);
    Task<bool> RevokeUserPermissionAsync(Guid userId, Permission permission);
    Task<List<UserPermission>> UpdateUserPermissionsAsync(Guid userId, List<Permission> permissions);

    // Role-level permissions
    Task<List<Permission>> GetByRoleAsync(string roleName);
    Task<List<Permission>> GetPermissionsByRoleIdAsync(Guid roleId);
    Task<List<RolePermission>> GrantRolePermissionsAsync(Guid roleId, List<Permission> permissions);
    Task<List<RolePermission>> UpdateRolePermissionsAsync(Guid roleId, List<Permission> permissions);

    // Seeding helpers
    Task SyncPermissionsAsync(IEnumerable<string> validPermissionNames);
    Task GrantAllPermissionsToRoleAsync(string roleName, IEnumerable<string> permissionNames);
}
