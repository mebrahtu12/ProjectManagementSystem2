
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskService(
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IProjectPhaseRepository phaseRepository,
    IProjectMilestoneRepository milestoneRepository,
    ITaskStatusRepository statusRepository,
    ITaskPriorityRepository priorityRepository,
    IOrganizationMemberRepository memberRepository,
    IProjectMemberRepository projectMemberRepository,
    ITaskAssigneeRepository taskAssigneeRepository,
    IOrganizationAuthorizationService authorizationService,
    IUnitOfWork unitOfWork) : ITaskService
{
    public async Task<TaskResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid reporterId,
        CreateTaskDto dto)
    {
        var project = await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

     await EnsureCanCreateTaskAsync(
    organizationId,
    projectId,
    reporterId);
        // The reporter must be an active member of this organization.
        var reporter = await memberRepository.GetByOrganizationAndUserAsync(
            organizationId,
            reporterId);

        if (reporter is null)
        {
            throw new InvalidOperationException(
                "The task reporter must be an active organization member.");
        }

        await ValidateTaskReferencesAsync(
            projectId,
            dto.PhaseId,
            dto.MilestoneId,
            dto.StatusId,
            dto.PriorityId,
            dto.StartDate,
            dto.DueDate);

        // A new task can optionally be a subtask of an existing task.
        if (dto.ParentTaskId.HasValue)
        {
            var parent = await taskRepository.GetByIdAndProjectAsync(
                projectId,
                dto.ParentTaskId.Value);

            if (parent is null)
            {
                throw new KeyNotFoundException(
                    "The parent task was not found in this project.");
            }
        }

        var taskId = Guid.NewGuid();

        var task = new Tasks
        {
            Id = taskId,
            ProjectId = projectId,
            PhaseId = dto.PhaseId,
            MilestoneId = dto.MilestoneId,

            // Top-level tasks reference themselves.
            ParentTaskId = dto.ParentTaskId ?? taskId,

            StatusId = dto.StatusId,
            PriorityId = dto.PriorityId,
            ReporterId = reporterId,

            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,

            StartDate = dto.StartDate,
            DueDate = dto.DueDate,
            Estimate = dto.Estimate,
            SortKey = dto.SortKey?.Trim() ?? string.Empty
        };

        await taskRepository.AddAsync(task);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task<IReadOnlyList<TaskResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var tasks = await taskRepository.GetByProjectIdAsync(projectId);

        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task was not found.");
        }

        return MapToResponse(task);
    }

    public async Task<TaskResponseDto> UpdateAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid requesterId,
    UpdateTaskDto dto)
    {
       await EnsureProjectCanBeModifiedAsync(
    organizationId,
    projectId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task was not found.");
        }

        await EnsureCanUpdateTaskAsync(
            organizationId,
            projectId,
            taskId,
            requesterId);

        await ValidateTaskReferencesAsync(
            projectId,
            dto.PhaseId,
            dto.MilestoneId,
            dto.StatusId,
            dto.PriorityId,
            dto.StartDate,
            dto.DueDate);

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim() ?? string.Empty;

        task.PhaseId = dto.PhaseId;
        task.MilestoneId = dto.MilestoneId;

        task.StatusId = dto.StatusId;
        task.PriorityId = dto.PriorityId;

        task.StartDate = dto.StartDate;
        task.DueDate = dto.DueDate;

        task.Estimate = dto.Estimate;
        task.SortKey = dto.SortKey?.Trim() ?? string.Empty;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(task);
    }


public async Task<TaskResponseDto> UpdateProgressAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid requesterId,
    UpdateTaskProgressDto dto)
{
    await EnsureProjectCanBeModifiedAsync(
        organizationId,
        projectId);

    // Verify that the task exists in this project.
    var task = await taskRepository.GetByIdAndProjectAsync(
        projectId,
        taskId);

    if (task is null)
    {
        throw new KeyNotFoundException("Task was not found.");
    }

    // Only project Members can use this restricted operation.
    var member = await projectMemberRepository
        .GetByProjectAndUserAsync(projectId, requesterId);

    if (member is null ||
        NormalizeStoredProjectRole(member.Role) !=
            ProjectRoleNames.Member)
    {
        throw new UnauthorizedAccessException(
            "Only project Members can use this progress update operation.");
    }

    // Verify that the Member is assigned to this task.
    var assignees = await taskAssigneeRepository
        .GetByTaskIdAsync(taskId);

    var isAssigned = false;

    foreach (var assignee in assignees)
    {
        var assignedMember = await projectMemberRepository
            .GetByIdAndProjectAsync(
                projectId,
                assignee.ProjectMemberId);

        if (assignedMember?.UserId == requesterId)
        {
            isAssigned = true;
            break;
        }
    }

    if (!isAssigned)
    {
        throw new UnauthorizedAccessException(
            "You can only update the progress of tasks assigned to you.");
    }

    // Verify that the selected status belongs to this project.
    var status = await statusRepository.GetByIdAndProjectAsync(
        projectId,
        dto.StatusId);

    if (status is null)
    {
        throw new InvalidOperationException(
            "The selected task status does not belong to this project.");
    }

    // Change only the task status.
    task.StatusId = dto.StatusId;

    await unitOfWork.SaveChangesAsync();

    return MapToResponse(task);
}

    public async Task DeleteAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid requesterId)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);
 
        await EnsureCanDeleteTaskAsync(
    organizationId,
    projectId,
    requesterId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task was not found.");
        }

        if (await taskRepository.HasChildrenAsync(taskId))
        {
            throw new InvalidOperationException(
                "This task has subtasks. Delete or move its subtasks first.");
        }

        await taskRepository.RemoveAsync(task);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Project> EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }

        return project;
    }

    private async Task<Project> EnsureProjectCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await EnsureProjectExistsAsync(
            organizationId,
            projectId);

        if (project.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Tasks cannot be modified in a completed or archived project.");
        }

        return project;
    }


private async Task EnsureCanCreateTaskAsync(
    Guid organizationId,
    Guid projectId,
    Guid userId)
{
    if (await IsOrganizationAdministratorAsync(organizationId, userId))
        return;

    var member = await projectMemberRepository
        .GetByProjectAndUserAsync(projectId, userId);

    if (member is null)
    {
        throw new UnauthorizedAccessException(
            "You must be a member of this project to create tasks.");
    }

    var role = NormalizeStoredProjectRole(member.Role);

    if (role is not (
        ProjectRoleNames.ProjectManager or
        ProjectRoleNames.TeamLead or
        ProjectRoleNames.Member))
    {
        throw new UnauthorizedAccessException(
            "Your project role does not allow task creation.");
    }
}

private async Task EnsureCanUpdateTaskAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid userId)
{
    if (await IsOrganizationAdministratorAsync(organizationId, userId))
        return;

    var member = await projectMemberRepository
        .GetByProjectAndUserAsync(projectId, userId);

    if (member is null)
    {
        throw new UnauthorizedAccessException(
            "You are not a member of this project.");
    }

    var role = NormalizeStoredProjectRole(member.Role);

    if (role is ProjectRoleNames.ProjectManager
        or ProjectRoleNames.TeamLead)
    {
        return;
    }

    if (role != ProjectRoleNames.Member)
    {
        throw new UnauthorizedAccessException(
            "Your project role does not allow task updates.");
    }

    var assignees = await taskAssigneeRepository
        .GetByTaskIdAsync(taskId);

    foreach (var assignee in assignees)
    {
        var assignedMember = await projectMemberRepository
            .GetByIdAndProjectAsync(
                projectId,
                assignee.ProjectMemberId);

        if (assignedMember?.UserId == userId)
            return;
    }

    throw new UnauthorizedAccessException(
        "You can only update tasks assigned to you.");
}

private async Task EnsureCanDeleteTaskAsync(
    Guid organizationId,
    Guid projectId,
    Guid userId)
{
    if (await IsOrganizationAdministratorAsync(organizationId, userId))
        return;

    var member = await projectMemberRepository
        .GetByProjectAndUserAsync(projectId, userId);

    if (member is null ||
        NormalizeStoredProjectRole(member.Role) !=
            ProjectRoleNames.ProjectManager)
    {
        throw new UnauthorizedAccessException(
            "Only Project Managers can delete tasks.");
    }
}

private async Task<bool> IsOrganizationAdministratorAsync(
    Guid organizationId,
    Guid userId)
{
    return await authorizationService.HasOrganizationRoleAsync(
        organizationId,
        userId,
        RoleNames.Owner,
        RoleNames.Admin);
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

    private async Task ValidateTaskReferencesAsync(
        Guid projectId,
        Guid phaseId,
        Guid milestoneId,
        Guid statusId,
        Guid priorityId,
        DateOnly startDate,
        DateOnly dueDate)
    {
        if (startDate > dueDate)
        {
            throw new InvalidOperationException(
                "Task start date cannot be later than its due date.");
        }

        var phase = await phaseRepository.GetByIdAndProjectAsync(
            projectId,
            phaseId);

        if (phase is null)
        {
            throw new KeyNotFoundException(
                "The selected phase was not found in this project.");
        }

        var milestone = await milestoneRepository.GetByIdAndProjectAsync(
            projectId,
            milestoneId);

        if (milestone is null)
        {
            throw new KeyNotFoundException(
                "The selected milestone was not found in this project.");
        }

        if (milestone.PhaseId != phaseId)
        {
            throw new InvalidOperationException(
                "The selected milestone does not belong to the selected phase.");
        }

        if (startDate < phase.StartDate || dueDate > phase.EndDate)
        {
            throw new InvalidOperationException(
                "Task dates must fall within the selected phase dates.");
        }

        if (dueDate > milestone.DueDate)
        {
            throw new InvalidOperationException(
                "Task due date cannot be later than the milestone due date.");
        }

        var status = await statusRepository.GetByIdAndProjectAsync(
            projectId,
            statusId);

        if (status is null)
        {
            throw new KeyNotFoundException(
                "The selected task status was not found in this project.");
        }

        var priority = await priorityRepository.GetByIdAndProjectAsync(
            projectId,
            priorityId);

        if (priority is null)
        {
            throw new KeyNotFoundException(
                "The selected task priority was not found in this project.");
        }
    }

    private static TaskResponseDto MapToResponse(Tasks task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            ProjectId = task.ProjectId,
            PhaseId = task.PhaseId,
            MilestoneId = task.MilestoneId,
            ParentTaskId = task.ParentTaskId,
            StatusId = task.StatusId,
            PriorityId = task.PriorityId,
            ReporterId = task.ReporterId,

            Title = task.Title,
            Description = task.Description,

            StartDate = task.StartDate,
            DueDate = task.DueDate,

            Estimate = task.Estimate,
            SortKey = task.SortKey,

            IsParentTask = task.ParentTaskId == task.Id
        };
    }
}
