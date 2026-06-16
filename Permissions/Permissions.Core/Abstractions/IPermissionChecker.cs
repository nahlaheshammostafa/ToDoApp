namespace Permissions.Core.Abstractions;

public interface IPermissionChecker
{
    Task<bool> IsPermissionGrantedAsync(Guid userId, string permission);
    Task<Dictionary<string, bool>> IsPermissionsGrantedAsync(Guid userId, params string[] permissions);
}
