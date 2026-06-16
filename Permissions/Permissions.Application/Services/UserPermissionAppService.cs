using Permissions.Application.Mapping;
using Permissions.Core.Abstractions;
using Permissions.Core.Dtos;
using Permissions.Core.Results;

namespace Permissions.Application.Services;

public class UserPermissionAppService : IUserPermissionAppService
{
    private readonly IPermissionRepository _repository;
    private readonly IPermissionCacheVersion _cacheVersion;

    public UserPermissionAppService(IPermissionRepository repository, IPermissionCacheVersion cacheVersion)
    {
        _repository = repository;
        _cacheVersion = cacheVersion;
    }

    public async Task<PermissionResult<UserPermissionDto>> GrantPermissionAsync(Guid userId, Guid permissionId)
    {
        var permission = await _repository.GetByIdAsync(permissionId);
        if (permission is null)
            return PermissionResult.Failure<UserPermissionDto>("Permission not found.");

        var userPermission = await _repository.GrantUserPermissionAsync(userId, permission);
        _cacheVersion.Invalidate();
        return PermissionResult.Success(userPermission.Map());
    }

    public async Task<PermissionResult> RevokePermissionAsync(Guid userId, Guid permissionId)
    {
        var permission = await _repository.GetByIdAsync(permissionId);
        if (permission is null)
            return PermissionResult.Failure("Permission not found.");

        var revoked = await _repository.RevokeUserPermissionAsync(userId, permission);
        if (!revoked)
            return PermissionResult.Failure("Failed to revoke permission.");

        _cacheVersion.Invalidate();
        return PermissionResult.Success();
    }
}
