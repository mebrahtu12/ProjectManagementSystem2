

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

        if (context.User.Identity?.IsAuthenticated != true)
            return;

        var userIdValue = context.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return;

        // Support both organization route parameter names.
        var routeValue =
            httpContext.Request.RouteValues["id"]
            ?? httpContext.Request.RouteValues["organizationId"];

        if (!Guid.TryParse(routeValue?.ToString(), out var organizationId))
            return;

        var hasPermission =
            await authorizationService.HasPermissionAsync(
                organizationId,
                userId,
                requirement.PermissionCode);

        if (hasPermission)
            context.Succeed(requirement);
    }
}

