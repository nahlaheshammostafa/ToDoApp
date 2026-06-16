using Microsoft.AspNetCore.Authorization;

namespace Permissions.Core.Requirements;

public record PermissionRequirement(string Permission) : IAuthorizationRequirement;
