
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Authorization;

public class PermissionAuthorizationHandler(
    IHttpContextAccessor httpContextAccessor,
    IOrganizationAuthorizationService authorizationService)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is null)
            return;

        // Get the authenticated user's ID.
        var userIdValue = context.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return;

        // Get the organization ID from the route.
        if (!httpContext.Request.RouteValues.TryGetValue(
                "id", out var routeValue))
            return;

        if (!Guid.TryParse(routeValue?.ToString(), out var organizationId))
            return;

        // Check the user's organization permission.
        var hasPermission =
            await authorizationService.HasPermissionAsync(
                organizationId,
                userId,
                requirement.PermissionCode);

        if (hasPermission)
            context.Succeed(requirement);
    }
}
