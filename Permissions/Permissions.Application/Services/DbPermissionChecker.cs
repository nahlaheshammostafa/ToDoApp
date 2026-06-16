using Microsoft.Extensions.DependencyInjection;
using Permissions.Core.Abstractions;

namespace Permissions.Application.Services;

public class DbPermissionChecker : IPermissionChecker
{
    private readonly IPermissionStore _store;
    private readonly IServiceProvider _serviceProvider;

    public DbPermissionChecker(IPermissionStore store, IServiceProvider serviceProvider)
    {
        _store = store;
        _serviceProvider = serviceProvider;
    }

    public async Task<bool> IsPermissionGrantedAsync(Guid userId, string permission)
    {
        if (_store.IsLoaded) return _store.Has(permission);

        await using var scope = _serviceProvider.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IPermissionRepository>();
        return await repository.HasPermissionAsync(userId, permission);
    }

    public async Task<Dictionary<string, bool>> IsPermissionsGrantedAsync(Guid userId, params string[] permissions)
    {
        if (_store.IsLoaded)
            return permissions.Distinct().ToDictionary(p => p, p => _store.Has(p), StringComparer.OrdinalIgnoreCase);

        await using var scope = _serviceProvider.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IPermissionRepository>();
        return await repository.HasPermissionsAsync(userId, permissions);
    }
}
