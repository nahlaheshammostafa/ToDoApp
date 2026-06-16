using Permissions.Core.Dtos;
using Permissions.Core.Results;

namespace Permissions.Core.Abstractions;

public interface IPermissionAppService
{
    Task<PermissionResult<List<PermissionDto>>> GetAllAsync();
    Task<PermissionResult<List<PermissionDto>>> GetByRoleAsync(string roleName);
}
