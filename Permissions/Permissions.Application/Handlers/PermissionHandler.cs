using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Permissions.Core.Abstractions;
using Permissions.Core.Requirements;
using System.Security.Claims;

namespace Permissions.Application.Handlers;

public class PermissionHandler(
    IPermissionStore store,
    IPermissionCacheVersion cacheVersion,
    IServiceScopeFactory scopeFactory)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userId = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userId is null) return;

        await store.EnsureLoadedAsync(cacheVersion.Current, async () =>
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IPermissionRepository>();
            return await repository.GetUserPermissionsAsync(new Guid(userId.Value));
        });

        if (store.Has(requirement.Permission))
            context.Succeed(requirement);
    }
}
