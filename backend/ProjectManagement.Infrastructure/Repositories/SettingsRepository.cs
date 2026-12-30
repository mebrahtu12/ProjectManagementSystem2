using System.Collections;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class SettingsRepository(AppDbContext context) : ISettingsRepository
{
    public Task<OrganizationSettings?> GetOrganizationSettingsAsync(Guid organizationId) =>
        context.OrganizationSettings.FirstOrDefaultAsync(x => x.OrganizationId == organizationId);

    public async Task AddOrganizationSettingsAsync(OrganizationSettings settings) =>
        await context.OrganizationSettings.AddAsync(settings);

    public async Task ApplyProjectDefaultsAsync(Guid organizationId, Guid projectId)
    {
        var settings = await GetOrganizationSettingsAsync(organizationId)
            ?? new OrganizationSettings { OrganizationId = organizationId };

        foreach (var line in Lines(settings.DefaultTaskStatuses))
        {
            var f = line.Split('|', StringSplitOptions.TrimEntries);
            if (f.Length == 3 && int.TryParse(f[2], out var order))
                await context.TaskStatuses.AddAsync(new taskStatus
                {
                    ProjectId = projectId, Name = f[0], Category = f[1], SortOrder = order
                });
        }
        foreach (var line in Lines(settings.DefaultTaskPriorities))
        {
            var f = line.Split('|', StringSplitOptions.TrimEntries);
            if (f.Length == 2)
                await context.TaskPriorities.AddAsync(new TaskPriority
                {
                    ProjectId = projectId, Name = f[0], Color = f[1]
                });
        }
        foreach (var line in Lines(settings.DefaultLabels))
        {
            var f = line.Split('|', StringSplitOptions.TrimEntries);
            if (f.Length == 2)
                await context.Labels.AddAsync(new Label
                {
                    ProjectId = projectId, Name = f[0], Color = f[1]
                });
        }
    }

    public async Task<object> BuildOrganizationExportAsync(Guid organizationId)
    {
        var organization = await context.Organizations.AsNoTracking()
            .FirstAsync(x => x.Id == organizationId);
        var settings = await context.OrganizationSettings.AsNoTracking()
            .FirstOrDefaultAsync(x => x.OrganizationId == organizationId);
        var members = await context.OrganizationMembers.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId)
            .Join(context.Users.AsNoTracking(), m => m.UserId, u => u.Id,
                (m, u) => new { m.Id, m.UserId, u.FullName, u.Email, m.Status, m.JoinedAt })
            .ToListAsync();
        var projects = await context.Projects.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId).ToListAsync();
        var projectIds = projects.Select(x => x.Id).ToList();
        var tasks = await context.Tasks.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var teams = await context.Teams.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId).ToListAsync();
        var roles = await context.Roles.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId).ToListAsync();
        var projectMembers = await context.ProjectMembers.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var taskStatuses = await context.TaskStatuses.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var taskPriorities = await context.TaskPriorities.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var labels = await context.Labels.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var sprints = await context.Sprints.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var phases = await context.ProjectPhases.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var milestones = await context.ProjectMilestones.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var goals = await context.ProjectGoals.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        var boards = await context.Boards.AsNoTracking()
            .Where(x => projectIds.Contains(x.ProjectId)).ToListAsync();
        // Passwords, password hashes, API keys and SSO secrets are
        // deliberately never part of the export.

        return new
        {
            exportedAt = DateTimeOffset.UtcNow,
            organization = new
            {
                organization.Id, organization.Name, organization.Slug,
                organization.Plan, organization.Status, organization.CreatedAt
            },
            settings,
            members,
            roles,
            projects,
            projectMembers,
            tasks,
            taskStatuses,
            taskPriorities,
            labels,
            sprints,
            phases,
            milestones,
            goals,
            boards,
            teams
        };
    }

    public async Task DeleteOrganizationDataAsync(Guid organizationId)
    {
        // Discover every row connected to this organization through known
        // foreign-key property names, then delete children before parents.
        // Users and global Permissions are never deleted.
        var known = new Dictionary<string, HashSet<Guid>>
        {
            ["OrganizationId"] = [organizationId],
            ["ProjectId"] = [], ["TaskId"] = [], ["ParentTaskId"] = [],
            ["TeamId"] = [], ["RoleId"] = [], ["OrganizationMemberId"] = [],
            ["BoardId"] = [], ["SprintId"] = [], ["GoalId"] = [],
            ["BaselineId"] = [], ["PhaseId"] = [], ["MilestoneId"] = [],
            ["StatusId"] = [], ["PriorityId"] = [], ["LabelId"] = [],
            ["FieldDefinitionId"] = [], ["ColumnId"] = [],
            ["ProjectMemberId"] = [], ["ResourceId"] = []
        };
        var typeToKey = new Dictionary<string, string>
        {
            [nameof(Project)] = "ProjectId", [nameof(Tasks)] = "TaskId",
            [nameof(Team)] = "TeamId", [nameof(Role)] = "RoleId",
            [nameof(OrganizationMember)] = "OrganizationMemberId",
            [nameof(Board)] = "BoardId", [nameof(Sprint)] = "SprintId",
            [nameof(ProjectGoal)] = "GoalId", [nameof(ProjectBaseline)] = "BaselineId",
            [nameof(ProjectPhase)] = "PhaseId", [nameof(ProjectMilestone)] = "MilestoneId",
            [nameof(taskStatus)] = "StatusId", [nameof(TaskPriority)] = "PriorityId",
            [nameof(Label)] = "LabelId", [nameof(CustomFieldDefinition)] = "FieldDefinitionId",
            [nameof(BoardColumn)] = "ColumnId", [nameof(ProjectMember)] = "ProjectMemberId"
        };

        var discovered = new List<object>();
        var discoveredKeys = new HashSet<string>();
        bool changed;
        do
        {
            changed = false;
            foreach (var entityType in context.Model.GetEntityTypes())
            {
                var clr = entityType.ClrType;
                if (clr == typeof(User) || clr == typeof(Permission)) continue;
                var setMethod = typeof(DbContext).GetMethods()
                    .First(m => m.Name == "Set" && m.IsGenericMethodDefinition &&
                                m.GetParameters().Length == 0)
                    .MakeGenericMethod(clr);
                var rows = ((IEnumerable)setMethod.Invoke(context, null)!)
                    .Cast<object>().ToList();
                foreach (var row in rows)
                {
                    var id = (Guid)(clr.GetProperty("Id")?.GetValue(row) ?? Guid.Empty);
                    var key = clr.FullName + ":" + id;
                    if (discoveredKeys.Contains(key)) continue;

                    var belongs = clr == typeof(Organization) && id == organizationId;
                    if (!belongs)
                    {
                        foreach (var (property, ids) in known)
                        {
                            var value = clr.GetProperty(property)?.GetValue(row);
                            // Boxed Guid? values arrive as Guid (or null), so one check covers both.
                            if (value is Guid guid && ids.Contains(guid)) { belongs = true; break; }
                        }
                    }
                    if (!belongs) continue;

                    discovered.Add(row);
                    discoveredKeys.Add(key);
                    changed = true;
                    if (typeToKey.TryGetValue(clr.Name, out var knownKey))
                    {
                        known[knownKey].Add(id);
                        if (knownKey == "ProjectId" || knownKey == "TeamId")
                            known["ResourceId"].Add(id);
                        if (knownKey == "TaskId")
                            known["ParentTaskId"].Add(id);
                    }
                }
            }
        } while (changed);

        foreach (var row in discovered.AsEnumerable().Reverse())
            context.Remove(row);
    }

    public async Task LeaveOrganizationAsync(Guid organizationId, Guid userId)
    {
        var membership = await context.OrganizationMembers
            .FirstOrDefaultAsync(x => x.OrganizationId == organizationId && x.UserId == userId);
        if (membership is null) return;

        var projectIds = await context.Projects
            .Where(x => x.OrganizationId == organizationId).Select(x => x.Id).ToListAsync();
        var projectMembers = await context.ProjectMembers
            .Where(x => x.UserId == userId && projectIds.Contains(x.ProjectId)).ToListAsync();
        var projectMemberIds = projectMembers.Select(x => x.Id).ToList();
        var taskIds = await context.Tasks
            .Where(x => projectIds.Contains(x.ProjectId)).Select(x => x.Id).ToListAsync();

        context.TaskAssignees.RemoveRange(await context.TaskAssignees
            .Where(x => projectMemberIds.Contains(x.ProjectMemberId)).ToListAsync());
        context.TaskWatchers.RemoveRange(await context.TaskWatchers
            .Where(x => x.UserId == userId && taskIds.Contains(x.TaskId)).ToListAsync());
        context.SavedViews.RemoveRange(await context.SavedViews
            .Where(x => x.OwnerId == userId && projectIds.Contains(x.ProjectId)).ToListAsync());
        context.ProjectMembers.RemoveRange(projectMembers);
        context.TeamMembers.RemoveRange(await context.TeamMembers
            .Where(x => x.OrganizationId == organizationId && x.UserId == userId).ToListAsync());
        context.ResourcePermissions.RemoveRange(await context.ResourcePermissions
            .Where(x => x.OrganizationId == organizationId && x.UserId == userId).ToListAsync());
        context.Notifications.RemoveRange(await context.Notifications
            .Where(x => x.OrganizationId == organizationId && x.UserId == userId).ToListAsync());
        context.MemberRoles.RemoveRange(await context.MemberRoles
            .Where(x => x.OrganizationMemberId == membership.Id).ToListAsync());
        context.OrganizationMembers.Remove(membership);
    }

    private static IEnumerable<string> Lines(string value) =>
        value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
