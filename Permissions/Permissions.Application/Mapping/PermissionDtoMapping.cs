using Permissions.Core.Dtos;
using Permissions.Core.Entities;

namespace Permissions.Application.Mapping;

public static class PermissionDtoMapping
{
    public static List<PermissionDto> MapList(this IList<Permission> permissions)
    {
        if (permissions is null) return [];

        return permissions.Select(p =>
        {
            var parts = string.IsNullOrWhiteSpace(p.Name)
                ? Array.Empty<string>()
                : p.Name.Split('.');

            return new PermissionDto
            {
                Id = p.Id,
                Name = p.Name,
                Group = parts.Length > 0 ? parts[0] : string.Empty,
                PermissionKey = parts.Length > 1 ? parts[1] : string.Empty,
                Key = parts.Length > 1 ? parts[1] : string.Empty,
                Permission = parts.Length > 2 ? parts[2] : string.Empty
            };
        }).ToList();
    }
}
