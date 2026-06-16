namespace Permissions.Core.Abstractions;

public interface IPermissionStore
{
    bool IsLoaded { get; }
    void Load(IEnumerable<string> permissions);
    bool Has(string permission);
    void Clear();
    Task EnsureLoadedAsync(long cacheVersion, Func<Task<IEnumerable<string>>> loader);
}
