namespace Permissions.Core.Dtos;

public class PermissionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string PermissionKey { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
}
