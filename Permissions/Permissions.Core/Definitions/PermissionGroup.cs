using Permissions.Core.Abstractions;

namespace Permissions.Core.Definitions;

public abstract class PermissionGroup : IPermissionGroup
{
    public abstract string GroupName { get; }
    public abstract List<string> Permissions { get; }

    public IEnumerable<PermissionDefinition> GetAll() =>
        Permissions.Select(p => new PermissionDefinition(p, GroupName));
}
