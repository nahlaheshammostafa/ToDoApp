using Permissions.Core.Dtos;
using Permissions.Core.Results;

namespace Permissions.Core.Abstractions;

public interface IUserPermissionAppService
{
    Task<PermissionResult<UserPermissionDto>> GrantPermissionAsync(Guid userId, Guid permissionId);
    Task<PermissionResult> RevokePermissionAsync(Guid userId, Guid permissionId);
}
