using ProjectManagement.Application.DTOs.TaskPriorities;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskPriorityService(
    ITaskPriorityRepository priorityRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ITaskPriorityService
{
    public async Task<TaskPriorityResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateTaskPriorityDto dto)
    {
        await GetProjectAsync(organizationId, projectId);

        var name = dto.Name.Trim();

        if (await priorityRepository.ExistsByNameAsync(projectId, name))
        {
            throw new InvalidOperationException(
                "A priority with this name already exists in this project.");
        }

        var priority = new TaskPriority
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = name,
            Color = dto.Color.Trim()
        };

        await priorityRepository.AddAsync(priority);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(priority);
    }

    public async Task<IReadOnlyList<TaskPriorityResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await GetProjectAsync(organizationId, projectId);

        var priorities =
            await priorityRepository.GetByProjectIdAsync(projectId);

        return priorities.Select(MapToResponse).ToList();
    }

    public async Task<TaskPriorityResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid priorityId)
    {
        await GetProjectAsync(organizationId, projectId);

        var priority =
            await priorityRepository.GetByIdAndProjectAsync(
                projectId,
                priorityId);

        if (priority is null)
        {
            throw new KeyNotFoundException("Task priority not found.");
        }

        return MapToResponse(priority);
    }

    public async Task<TaskPriorityResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid priorityId,
        UpdateTaskPriorityDto dto)
    {
        await GetProjectAsync(organizationId, projectId);

        var priority =
            await priorityRepository.GetByIdAndProjectAsync(
                projectId,
                priorityId);

        if (priority is null)
        {
            throw new KeyNotFoundException("Task priority not found.");
        }

        var name = dto.Name.Trim();

        if (await priorityRepository.ExistsByNameAsync(
                projectId, name, priorityId))
        {
            throw new InvalidOperationException(
                "Another priority already uses this name.");
        }

        priority.Name = name;
        priority.Color = dto.Color.Trim();

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(priority);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid priorityId)
    {
        await GetProjectAsync(organizationId, projectId);

        var priority =
            await priorityRepository.GetByIdAndProjectAsync(
                projectId,
                priorityId);

        if (priority is null)
        {
            throw new KeyNotFoundException("Task priority not found.");
        }

        if (await priorityRepository.IsUsedByTasksAsync(priorityId))
        {
            throw new InvalidOperationException(
                "This priority is assigned to tasks and cannot be deleted.");
        }

        await priorityRepository.RemoveAsync(priority);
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

    private static TaskPriorityResponseDto MapToResponse(
        TaskPriority priority)
    {
        return new TaskPriorityResponseDto
        {
            Id = priority.Id,
            ProjectId = priority.ProjectId,
            Name = priority.Name,
            Color = priority.Color
        };
    }
}
