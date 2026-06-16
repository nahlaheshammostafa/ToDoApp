using Permissions.Core.Dtos;
using Permissions.Core.Entities;

namespace Permissions.Application.Mapping;

public static class UserPermissionDtoMapping
{
    public static UserPermissionDto Map(this UserPermission entity) => new()
    {
        Id = entity.Id,
        UserId = entity.UserId,
        PermissionId = entity.PermissionId,
        IsGranted = entity.IsGranted
    };
}
