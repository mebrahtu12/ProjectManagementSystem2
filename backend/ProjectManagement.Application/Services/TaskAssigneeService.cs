using ProjectManagement.Application.DTOs.TaskAssignees;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskAssigneeService(
    ITaskAssigneeRepository assigneeRepository,
    ITaskRepository taskRepository,
    IProjectMemberRepository projectMemberRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ITaskAssigneeService
{
    public async Task<TaskAssigneeResponseDto> AddAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        CreateTaskAssigneeDto dto)
    {
        var project = await GetProjectAsync(
            organizationId,
            projectId);

        EnsureProjectCanBeModified(project);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task not found.");
        }

        if (dto.ProjectMemberId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid project member is required.");
        }

        var member =
            await projectMemberRepository.GetByIdAndProjectAsync(
                projectId,
                dto.ProjectMemberId);

        if (member is null)
        {
            throw new KeyNotFoundException(
                "Project member not found.");
        }

        var alreadyAssigned =
            await assigneeRepository.ExistsAsync(
                taskId,
                dto.ProjectMemberId);

        if (alreadyAssigned)
        {
            throw new InvalidOperationException(
                "This project member is already assigned to the task.");
        }

        var assignee = new TaskAssignee
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            ProjectMemberId = dto.ProjectMemberId,
            AssignedAt = DateTimeOffset.UtcNow
        };

        await assigneeRepository.AddAsync(assignee);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(assignee, member.UserId);
    }

    public async Task<IReadOnlyList<TaskAssigneeResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId)
    {
        await GetProjectAsync(organizationId, projectId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task not found.");
        }

        var assignees =
            await assigneeRepository.GetByTaskIdAsync(taskId);

        var responses = new List<TaskAssigneeResponseDto>();

        foreach (var assignee in assignees)
        {
            var member =
                await projectMemberRepository.GetByIdAndProjectAsync(
                    projectId,
                    assignee.ProjectMemberId);

            if (member is null)
            {
                continue;
            }

            responses.Add(
                MapToResponse(assignee, member.UserId));
        }

        return responses;
    }

    public async Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid assigneeId)
    {
        var project = await GetProjectAsync(
            organizationId,
            projectId);

        EnsureProjectCanBeModified(project);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task not found.");
        }

        var assignee =
            await assigneeRepository.GetByIdAndTaskAsync(
                taskId,
                assigneeId);

        if (assignee is null)
        {
            throw new KeyNotFoundException(
                "Task assignee not found.");
        }

        await assigneeRepository.RemoveAsync(assignee);

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Project> GetProjectAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        return project;
    }

    private static void EnsureProjectCanBeModified(Project project)
    {
        if (project.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Cannot modify assignees of a completed or archived project.");
        }
    }

    private static TaskAssigneeResponseDto MapToResponse(
        TaskAssignee assignee,
        Guid userId)
    {
        return new TaskAssigneeResponseDto
        {
            Id = assignee.Id,
            TaskId = assignee.TaskId,
            ProjectMemberId = assignee.ProjectMemberId,
            UserId = userId,
            AssignedAt = assignee.AssignedAt
        };
    }
}
