using Permissions.Application.Mapping;
using Permissions.Core.Abstractions;
using Permissions.Core.Dtos;
using Permissions.Core.Results;

namespace Permissions.Application.Services;

public class PermissionAppService : IPermissionAppService
{
    private readonly IPermissionRepository _repository;

    public PermissionAppService(IPermissionRepository repository)
    {
        _repository = repository;
    }

    public async Task<PermissionResult<List<PermissionDto>>> GetAllAsync()
    {
        var permissions = await _repository.GetAllAsync();
        return PermissionResult.Success(permissions.MapList());
    }

    public async Task<PermissionResult<List<PermissionDto>>> GetByRoleAsync(string roleName)
    {
        var permissions = await _repository.GetByRoleAsync(roleName);
        return PermissionResult.Success(permissions.MapList());
    }
}
