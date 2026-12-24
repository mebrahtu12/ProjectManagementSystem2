using ProjectManagement.Application.DTOs.TaskStatuses;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskStatusService(
    ITaskStatusRepository statusRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ITaskStatusService
{
    private static readonly string[] AllowedCategories =
    {
        "ToDo",
        "InProgress",
        "Done",
        "Cancelled"
    };

    public async Task<TaskStatusResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateTaskStatusDto dto)
    {
        await GetProjectAsync(organizationId, projectId);

        ValidateCategory(dto.Category);

        var name = dto.Name.Trim();

        if (await statusRepository.ExistsByNameAsync(projectId, name))
        {
            throw new InvalidOperationException(
                "A task status with this name already exists in this project.");
        }

        var existingStatuses =
            (await statusRepository.GetTrackedByProjectIdAsync(projectId))
            .ToList();

        NormalizeSortOrders(existingStatuses);

        // Insert at the chosen position: statuses currently at or after
        // that position move one place later in the same save.
        foreach (var existingStatus in existingStatuses.Where(
                     s => s.SortOrder >= dto.SortOrder))
        {
            existingStatus.SortOrder++;
        }

        var status = new taskStatus
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = name,
            Category = NormalizeCategory(dto.Category),
            SortOrder = dto.SortOrder
        };

        await statusRepository.AddAsync(status);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(status);
    }

    public async Task<IReadOnlyList<TaskStatusResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await GetProjectAsync(organizationId, projectId);

        var statuses =
            await statusRepository.GetByProjectIdAsync(projectId);

        return statuses.Select(MapToResponse).ToList();
    }

    public async Task<TaskStatusResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid statusId)
    {
        await GetProjectAsync(organizationId, projectId);

        var status =
            await statusRepository.GetByIdAndProjectAsync(
                projectId,
                statusId);

        if (status is null)
        {
            throw new KeyNotFoundException("Task status not found.");
        }

        return MapToResponse(status);
    }

    public async Task<TaskStatusResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid statusId,
        UpdateTaskStatusDto dto)
    {
        await GetProjectAsync(organizationId, projectId);

        ValidateCategory(dto.Category);

        var existingStatuses =
            (await statusRepository.GetTrackedByProjectIdAsync(projectId))
            .ToList();

        var status = existingStatuses.FirstOrDefault(
            s => s.Id == statusId);

        if (status is null)
        {
            throw new KeyNotFoundException("Task status not found.");
        }

        var name = dto.Name.Trim();

        if (await statusRepository.ExistsByNameAsync(
                projectId, name, statusId))
        {
            throw new InvalidOperationException(
                "Another task status already uses this name.");
        }

        NormalizeSortOrders(existingStatuses);

        var previousSortOrder = status.SortOrder;

        if (dto.SortOrder < previousSortOrder)
        {
            foreach (var existingStatus in existingStatuses.Where(
                         s => s.Id != statusId &&
                              s.SortOrder >= dto.SortOrder &&
                              s.SortOrder < previousSortOrder))
            {
                existingStatus.SortOrder++;
            }
        }
        else if (dto.SortOrder > previousSortOrder)
        {
            foreach (var existingStatus in existingStatuses.Where(
                         s => s.Id != statusId &&
                              s.SortOrder > previousSortOrder &&
                              s.SortOrder <= dto.SortOrder))
            {
                existingStatus.SortOrder--;
            }
        }

        status.Name = name;
        status.Category = NormalizeCategory(dto.Category);
        status.SortOrder = dto.SortOrder;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(status);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid statusId)
    {
        await GetProjectAsync(organizationId, projectId);

        var status =
            await statusRepository.GetByIdAndProjectAsync(
                projectId,
                statusId);

        if (status is null)
        {
            throw new KeyNotFoundException("Task status not found.");
        }

        var usedBy = new List<string>();

        if (await statusRepository.IsUsedByTasksAsync(statusId))
        {
            usedBy.Add("tasks");
        }

        if (await statusRepository.IsUsedByWorkflowTransitionsAsync(statusId))
        {
            usedBy.Add("workflow transitions");
        }

        if (await statusRepository.IsUsedByBoardColumnsAsync(statusId))
        {
            usedBy.Add("board columns");
        }

        if (usedBy.Count > 0)
        {
            throw new InvalidOperationException(
                $"This status cannot be deleted because it is used by {string.Join(", ", usedBy)}. " +
                "Move or remove those items first, then delete the status.");
        }

        await statusRepository.RemoveAsync(status);
        await unitOfWork.SaveChangesAsync();
    }

    private static void NormalizeSortOrders(
        IReadOnlyList<taskStatus> statuses)
    {
        // Older data may contain duplicate sort orders. Preserve the
        // displayed order, but make every position unique before a
        // create/update inserts or moves a status.
        var previousSortOrder = int.MinValue;

        foreach (var status in statuses)
        {
            if (status.SortOrder <= previousSortOrder)
            {
                status.SortOrder = previousSortOrder + 1;
            }

            previousSortOrder = status.SortOrder;
        }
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

    private static void ValidateCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category) ||
            !AllowedCategories.Contains(
                category.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Category must be ToDo, InProgress, Done, or Cancelled.");
        }
    }

    private static string NormalizeCategory(string category)
    {
        return AllowedCategories.First(c =>
            c.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static TaskStatusResponseDto MapToResponse(taskStatus status)
    {
        return new TaskStatusResponseDto
        {
            Id = status.Id,
            ProjectId = status.ProjectId,
            Name = status.Name,
            Category = status.Category,
            SortOrder = status.SortOrder
        };
    }
}
