using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Authorization;

public class PermissionAuthorizationHandler(
    IHttpContextAccessor httpContextAccessor,
    IOrganizationAuthorizationService authorizationService,
    IProjectRepository projectRepository,
    IProjectMemberRepository projectMemberRepository)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is null ||
            context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var userIdValue =
            context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return;

        var organizationRouteValue =
            httpContext.Request.RouteValues["id"]
            ?? httpContext.Request.RouteValues["organizationId"];

        if (!Guid.TryParse(
                organizationRouteValue?.ToString(),
                out var organizationId))
        {
            return;
        }

        // Routes without a projectId retain organization-level authorization.
        var projectRouteValue =
            httpContext.Request.RouteValues["projectId"];

        if (projectRouteValue is null)
        {
            var hasOrganizationPermission =
                await authorizationService.HasPermissionAsync(
                    organizationId,
                    userId,
                    requirement.PermissionCode);

            if (hasOrganizationPermission)
                context.Succeed(requirement);

            return;
        }

        // A project-specific route must have a valid projectId.
        if (!Guid.TryParse(
                projectRouteValue.ToString(),
                out var projectId))
        {
            return;
        }

        // Verify that the project actually belongs to this organization.
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
            return;

        // Organization Owner/Admin can access projects without
        // having individual ProjectMember records.
        var isOrganizationAdmin =
            await authorizationService.HasOrganizationRoleAsync(
                organizationId,
                userId,
                RoleNames.Owner,
                RoleNames.Admin);

        if (isOrganizationAdmin)
        {
            var hasOrganizationPermission =
                await authorizationService.HasPermissionAsync(
                    organizationId,
                    userId,
                    requirement.PermissionCode);

            if (hasOrganizationPermission)
                context.Succeed(requirement);

            return;
        }

        // All other users must belong to this exact project.
        var projectMember =
            await projectMemberRepository.GetByProjectAndUserAsync(
                projectId,
                userId);

        if (projectMember is null)
            return;

        var projectRole = NormalizeStoredProjectRole(
            projectMember.Role);

        var allowed = requirement.PermissionCode switch
        {
            PermissionCodes.ProjectsRead =>
                projectRole is ProjectRoleNames.ProjectManager
                    or ProjectRoleNames.TeamLead
                    or ProjectRoleNames.Member,

            PermissionCodes.TasksRead =>
                projectRole is ProjectRoleNames.ProjectManager
                    or ProjectRoleNames.TeamLead
                    or ProjectRoleNames.Member,

            PermissionCodes.ProjectsManage =>
                projectRole == ProjectRoleNames.ProjectManager,

            PermissionCodes.TasksManage =>
                projectRole == ProjectRoleNames.ProjectManager,

            _ => false
        };

        if (allowed)
            context.Succeed(requirement);
    }

    private static string NormalizeStoredProjectRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return string.Empty;

        return role.Trim().ToUpperInvariant() switch
        {
            "PROJECTMANAGER" or "MANAGER" =>
                ProjectRoleNames.ProjectManager,

            "TEAMLEAD" =>
                ProjectRoleNames.TeamLead,

            "MEMBER" or "VIEWER" =>
                ProjectRoleNames.Member,

            _ => string.Empty
        };
    }
}