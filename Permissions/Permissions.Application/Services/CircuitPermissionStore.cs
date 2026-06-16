using Permissions.Core.Abstractions;
using System.Collections.Frozen;

namespace Permissions.Application.Services;

public sealed class CircuitPermissionStore : IPermissionStore
{
    private FrozenSet<string> _permissions = FrozenSet<string>.Empty;
    private bool _loaded;
    private long _loadedAtVersion = -1;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public bool IsLoaded => _loaded;

    public void Load(IEnumerable<string> permissions)
    {
        _permissions = permissions.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
        _loaded = true;
    }

    public bool Has(string permission) => _permissions.Contains(permission);

    public void Clear()
    {
        _permissions = FrozenSet<string>.Empty;
        _loaded = false;
        _loadedAtVersion = -1;
    }

    public async Task EnsureLoadedAsync(long cacheVersion, Func<Task<IEnumerable<string>>> loader)
    {
        if (_loaded && _loadedAtVersion == cacheVersion) return;

        await _lock.WaitAsync();
        try
        {
            if (_loaded && _loadedAtVersion == cacheVersion) return;

            var permissions = await loader();
            _permissions = permissions.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
            _loadedAtVersion = cacheVersion;
            _loaded = true;
        }
        finally
        {
            _lock.Release();
        }
    }
}
