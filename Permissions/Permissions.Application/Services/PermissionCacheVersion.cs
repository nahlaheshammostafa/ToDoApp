using Permissions.Core.Abstractions;

namespace Permissions.Application.Services;

public sealed class PermissionCacheVersion : IPermissionCacheVersion
{
    private long _version = 0;

    public long Current => Volatile.Read(ref _version);

    public event Action? OnInvalidated;

    public void Invalidate()
    {
        Interlocked.Increment(ref _version);
        OnInvalidated?.Invoke();
    }
}
