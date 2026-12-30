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
    IProjectMemberRepository projectMemberRepository,
    ITeamRepository teamRepository,
    ITeamMemberRepository teamMemberRepository,
    IResourcePermissionRepository resourcePermissionRepository,
    IOrganizationRepository organizationRepository)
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

        // Deactivated organization (Settings Danger zone): only the
        // Owner keeps access, so they can export, reactivate, or delete
        // it. Admins and members are locked out until reactivation.
        var organization =
            await organizationRepository.GetByIdAsync(organizationId);
        if (organization is null)
            return;
        if (!string.Equals(organization.Status, "Active",
                StringComparison.OrdinalIgnoreCase) &&
            !await authorizationService.HasOrganizationRoleAsync(
                organizationId, userId, RoleNames.Owner))
            return;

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

            // ProjectManager and TeamLead manage tasks and assignment.
            // Member updates only assigned-task progress.
            PermissionCodes.TasksManage =>
                projectRole is ProjectRoleNames.ProjectManager
                    or ProjectRoleNames.TeamLead,

            _ => false
        };

        if (!allowed)
            return;

        // Project-team permission set by the ProjectManager can
        // restrict writing (Read), but never exceeds the role above.
        if (requirement.PermissionCode is PermissionCodes.ProjectsManage
                or PermissionCodes.TasksManage)
        {
            var area = httpContext.Request.Path.Value ?? string.Empty;
            var resourceType =
                area.Contains("/tasks", StringComparison.OrdinalIgnoreCase) ? "Tasks" :
                area.Contains("/sprints", StringComparison.OrdinalIgnoreCase) ? "Sprints" :
                area.Contains("/retrospectives", StringComparison.OrdinalIgnoreCase) ? "Retrospectives" :
                area.Contains("/members", StringComparison.OrdinalIgnoreCase) ? "Members" :
                "Planning";

            var projectTeams = (await teamRepository
                    .GetByOrganizationIdAsync(organizationId))
                .Where(team => team.ProjectId == projectId && team.Status == "Active")
                .ToList();

            var permissions = await resourcePermissionRepository
                .GetByOrganizationIdAsync(organizationId);

            foreach (var team in projectTeams)
            {
                var membership = await teamMemberRepository
                    .GetByTeamAndUserAsync(team.Id, userId);
                if (membership is null || membership.Status != "Active")
                    continue;

                var permission = permissions.FirstOrDefault(item =>
                    item.TeamId == team.Id &&
                    item.ResourceId == projectId &&
                    item.ResourceType == resourceType);

                if (permission?.AccessLevel == "Read")
                    return;
            }
        }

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