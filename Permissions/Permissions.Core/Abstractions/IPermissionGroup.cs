using Permissions.Core.Definitions;

namespace Permissions.Core.Abstractions;

public interface IPermissionGroup
{
    string GroupName { get; }
    List<string> Permissions { get; }
    IEnumerable<PermissionDefinition> GetAll();
}
