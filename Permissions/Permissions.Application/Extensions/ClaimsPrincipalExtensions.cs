using Permissions.Core.Abstractions;
using System.Security.Claims;

namespace Permissions.Application.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static async Task<bool> HasPermissionAsync(
        this ClaimsPrincipal principal,
        string permission,
        IPermissionChecker checker)
    {
        var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return false;

        return await checker.IsPermissionGrantedAsync(userId, permission);
    }

    public static async Task<Dictionary<string, bool>> HasPermissionsAsync(
        this ClaimsPrincipal principal,
        string[] permissions,
        IPermissionChecker checker)
    {
        var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return permissions.Distinct().ToDictionary(p => p, _ => false, StringComparer.OrdinalIgnoreCase);

        return await checker.IsPermissionsGrantedAsync(userId, permissions);
    }
}
