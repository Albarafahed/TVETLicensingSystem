using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TVETLicensing.Api.Authorization;

public sealed class UserOwnerOrAdminHandler
    : AuthorizationHandler<UserOwnerOrAdminRequirement, int>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        UserOwnerOrAdminRequirement requirement,
        int userId)
    {
        // Admin has full access.
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Check resource ownership.
        var authenticatedUserId = context.User
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(authenticatedUserId, out var currentUserId) &&
            currentUserId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}