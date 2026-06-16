namespace Permissions.Core.Abstractions;

public interface IPermissionCacheVersion
{
    long Current { get; }
    void Invalidate();

    /// Fired on any thread when permissions change.
    /// Subscribers must marshal back to their sync context before touching UI state.
    event Action? OnInvalidated;
}
