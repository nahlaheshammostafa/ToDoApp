using Microsoft.EntityFrameworkCore;
using Permissions.Core.Abstractions;
using Permissions.Core.Entities;
using Permissions.Data.EfCore.DbContext;

namespace Permissions.Data.EfCore.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly IPermissionDbContext _db;

    public PermissionRepository(IPermissionDbContext db)
    {
        _db = db;
    }

    // ── Basic reads ──────────────────────────────────────────────────────────

    public async Task<IList<Permission>> GetAllAsync() =>
        await _db.Permissions.AsNoTracking().ToListAsync();

    public async Task<Permission?> GetByIdAsync(Guid id) =>
        await _db.Permissions.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    // ── Permission checks ────────────────────────────────────────────────────

    public async Task<bool> HasPermissionAsync(Guid userId, string permissionName) =>
        (await HasPermissionsAsync(userId, permissionName))[permissionName];

    public async Task<Dictionary<string, bool>> HasPermissionsAsync(Guid userId, params string[] permissions)
    {
        var roleIds = await _db.UserRoles.AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        var query =
            from permission in _db.Permissions.AsNoTracking()
            where permissions.Contains(permission.Name)
            join up in _db.UserPermissions.AsNoTracking().Where(x => x.UserId == userId)
                on permission.Id equals up.PermissionId into ups
            from up in ups.DefaultIfEmpty()
            join rp in _db.RolePermissions.AsNoTracking().Where(x => roleIds.Contains(x.RoleId))
                on permission.Id equals rp.PermissionId into rps
            select new
            {
                permission.Name,
                UserGranted = up != null ? (bool?)up.IsGranted : null,
                RoleGranted = rps.Any(r => r.IsGranted)
            };

        var rows = await query.ToListAsync();

        return rows
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var userOverride = g.Select(x => x.UserGranted).FirstOrDefault(v => v.HasValue);
                    return userOverride ?? g.Any(x => x.RoleGranted);
                },
                StringComparer.OrdinalIgnoreCase);
    }

    // ── User permission overrides ────────────────────────────────────────────

    public async Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId)
    {
        var roleIds = await _db.UserRoles.AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        var query =
            from permission in _db.Permissions.AsNoTracking()
            join up in _db.UserPermissions.AsNoTracking().Where(x => x.UserId == userId)
                on permission.Id equals up.PermissionId into ups
            from up in ups.DefaultIfEmpty()
            join rp in _db.RolePermissions.AsNoTracking().Where(x => roleIds.Contains(x.RoleId))
                on permission.Id equals rp.PermissionId into rps
            select new
            {
                permission.Name,
                UserGranted = up != null ? (bool?)up.IsGranted : null,
                RoleGranted = rps.Any(r => r.IsGranted)
            };

        var rows = await query.ToListAsync();

        return rows
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .Where(g =>
            {
                var userOverride = g.Select(x => x.UserGranted).FirstOrDefault(v => v.HasValue);
                return userOverride.HasValue ? userOverride.Value : g.Any(x => x.RoleGranted);
            })
            .Select(g => g.Key);
    }

    public async Task<List<Permission>> GetPermissionsByUserIdAsync(Guid userId) =>
        await (from up in _db.UserPermissions.AsNoTracking()
               join p in _db.Permissions.AsNoTracking() on up.PermissionId equals p.Id
               where up.UserId == userId
               select p).ToListAsync();

    public async Task<UserPermission> GrantUserPermissionAsync(Guid userId, Permission permission)
    {
        var existing = await _db.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permission.Id);

        if (existing is not null)
        {
            existing.IsGranted = true;
        }
        else
        {
            existing = new UserPermission { UserId = userId, PermissionId = permission.Id, IsGranted = true };
            await _db.UserPermissions.AddAsync(existing);
        }

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<List<UserPermission>> GrantUserPermissionsAsync(Guid userId, List<Permission> permissions)
    {
        var permissionIds = permissions.Select(p => p.Id).ToList();
        var existingMap = await _db.UserPermissions
            .Where(up => up.UserId == userId && permissionIds.Contains(up.PermissionId))
            .ToDictionaryAsync(up => up.PermissionId);

        var result = new List<UserPermission>();

        foreach (var permission in permissions)
        {
            if (existingMap.TryGetValue(permission.Id, out var existing))
            {
                existing.IsGranted = true;
                result.Add(existing);
            }
            else
            {
                var newEntry = new UserPermission { UserId = userId, PermissionId = permission.Id, IsGranted = true };
                await _db.UserPermissions.AddAsync(newEntry);
                result.Add(newEntry);
            }
        }

        await _db.SaveChangesAsync();
        return result;
    }

    // FIX: was AsNoTracking — EF would never detect the change. Now tracked so SaveChanges works.
    public async Task<bool> RevokeUserPermissionAsync(Guid userId, Permission permission)
    {
        var existing = await _db.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permission.Id);

        if (existing is null || !existing.IsGranted)
            return true;

        existing.IsGranted = false;
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<List<UserPermission>> UpdateUserPermissionsAsync(Guid userId, List<Permission> permissions)
    {
        var permissionIds = permissions.Select(p => p.Id).ToHashSet();
        var existing = await _db.UserPermissions.Where(up => up.UserId == userId).ToListAsync();

        var toRemove = existing.Where(up => !permissionIds.Contains(up.PermissionId)).ToList();
        if (toRemove.Count > 0)
            _db.UserPermissions.RemoveRange(toRemove);

        var existingIds = existing.Select(up => up.PermissionId).ToHashSet();
        var toAdd = permissions
            .Where(p => !existingIds.Contains(p.Id))
            .Select(p => new UserPermission { UserId = userId, PermissionId = p.Id, IsGranted = true }); // FIX: IsGranted = true

        await _db.UserPermissions.AddRangeAsync(toAdd);
        await _db.SaveChangesAsync();

        return await _db.UserPermissions.Where(up => up.UserId == userId).ToListAsync();
    }

    // ── Role permissions ─────────────────────────────────────────────────────

    public async Task<List<Permission>> GetByRoleAsync(string roleName) =>
        await (from p in _db.Permissions.AsNoTracking()
               join rp in _db.RolePermissions.AsNoTracking() on p.Id equals rp.PermissionId
               join r in _db.Roles.AsNoTracking() on rp.RoleId equals r.Id
               where r.Name == roleName
               select p).ToListAsync();

    public async Task<List<Permission>> GetPermissionsByRoleIdAsync(Guid roleId) =>
        await (from rp in _db.RolePermissions.AsNoTracking()
               join p in _db.Permissions.AsNoTracking() on rp.PermissionId equals p.Id
               where rp.RoleId == roleId
               select p).ToListAsync();

    public async Task<List<RolePermission>> GrantRolePermissionsAsync(Guid roleId, List<Permission> permissions)
    {
        var permissionIds = permissions.Select(p => p.Id).ToList();
        var existingMap = await _db.RolePermissions
            .Where(rp => rp.RoleId == roleId && permissionIds.Contains(rp.PermissionId))
            .ToDictionaryAsync(rp => rp.PermissionId);

        var result = new List<RolePermission>();

        foreach (var permission in permissions)
        {
            if (existingMap.TryGetValue(permission.Id, out var existing))
            {
                existing.IsGranted = true;
                result.Add(existing);
            }
            else
            {
                var newEntry = new RolePermission { RoleId = roleId, PermissionId = permission.Id, IsGranted = true };
                await _db.RolePermissions.AddAsync(newEntry);
                result.Add(newEntry);
            }
        }

        await _db.SaveChangesAsync();
        return result;
    }

    public async Task<List<RolePermission>> UpdateRolePermissionsAsync(Guid roleId, List<Permission> permissions)
    {
        var permissionIds = permissions.Select(p => p.Id).ToHashSet();
        var existing = await _db.RolePermissions.Where(rp => rp.RoleId == roleId).ToListAsync();

        var toRemove = existing.Where(rp => !permissionIds.Contains(rp.PermissionId)).ToList();
        if (toRemove.Count > 0)
            _db.RolePermissions.RemoveRange(toRemove);

        var existingIds = existing.Select(rp => rp.PermissionId).ToHashSet();
        var toAdd = permissions
            .Where(p => !existingIds.Contains(p.Id))
            .Select(p => new RolePermission { RoleId = roleId, PermissionId = p.Id, IsGranted = true });

        await _db.RolePermissions.AddRangeAsync(toAdd);
        await _db.SaveChangesAsync();

        return await _db.RolePermissions.Where(rp => rp.RoleId == roleId).ToListAsync();
    }

    // ── Seeding ──────────────────────────────────────────────────────────────

    public async Task SyncPermissionsAsync(IEnumerable<string> validPermissionNames)
    {
        var validNames = validPermissionNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Add new permissions
        var existingNames = await _db.Permissions.Select(p => p.Name).ToHashSetAsync(StringComparer.OrdinalIgnoreCase);
        var toAdd = validNames.Except(existingNames)
            .Select(name => new Permission { Name = name });
        await _db.Permissions.AddRangeAsync(toAdd);

        // Remove obsolete permissions and their role assignments
        var obsolete = await _db.Permissions.Where(p => !validNames.Contains(p.Name)).ToListAsync();
        if (obsolete.Count > 0)
        {
            var obsoleteIds = obsolete.Select(p => p.Id).ToList();
            var staleRolePerms = await _db.RolePermissions
                .Where(rp => obsoleteIds.Contains(rp.PermissionId))
                .ToListAsync();
            _db.RolePermissions.RemoveRange(staleRolePerms);
            _db.Permissions.RemoveRange(obsolete);
        }

        await _db.SaveChangesAsync();
    }

    public async Task GrantAllPermissionsToRoleAsync(string roleName, IEnumerable<string> permissionNames)
    {
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
        if (role is null) return;

        var names = permissionNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var permissions = await _db.Permissions.Where(p => names.Contains(p.Name)).ToListAsync();
        var existingIds = await _db.RolePermissions
            .Where(rp => rp.RoleId == role.Id)
            .Select(rp => rp.PermissionId)
            .ToHashSetAsync();

        var toAdd = permissions
            .Where(p => !existingIds.Contains(p.Id))
            .Select(p => new RolePermission { RoleId = role.Id, PermissionId = p.Id, IsGranted = true });

        await _db.RolePermissions.AddRangeAsync(toAdd);
        await _db.SaveChangesAsync();
    }
}
