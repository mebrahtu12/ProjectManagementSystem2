
using ProjectManagement.Application.DTOs.TaskLabels;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskLabelService(
    ITaskLabelRepository taskLabelRepository,
    ITaskRepository taskRepository,
    ILabelRepository labelRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ITaskLabelService
{
    public async Task<IReadOnlyList<TaskLabelResponseDto>> GetByTaskAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId)
    {
        await EnsureTaskExistsAsync(
            organizationId, projectId, taskId);

        var assignments =
            await taskLabelRepository.GetByTaskIdAsync(taskId);

        var results = new List<TaskLabelResponseDto>();

        foreach (var assignment in assignments)
        {
            var label = await labelRepository.GetByIdAndProjectAsync(
                projectId,
                assignment.LabelId);

            if (label is not null)
            {
                results.Add(MapToResponse(assignment, label));
            }
        }

        return results;
    }

    public async Task<TaskLabelResponseDto> AssignAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid labelId)
    {
        await EnsureTaskExistsAsync(
            organizationId, projectId, taskId);

        var label = await labelRepository.GetByIdAndProjectAsync(
            projectId, labelId);

        if (label is null)
        {
            throw new KeyNotFoundException(
                "Label was not found in this project.");
        }

        if (await taskLabelRepository.ExistsAsync(taskId, labelId))
        {
            throw new InvalidOperationException(
                "This label is already assigned to the task.");
        }

        var assignment = new TaskLabel
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            LabelId = labelId
        };

        await taskLabelRepository.AddAsync(assignment);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(assignment, label);
    }

    public async Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid labelId)
    {
        await EnsureTaskExistsAsync(
            organizationId, projectId, taskId);

        var assignment =
            await taskLabelRepository.GetByTaskAndLabelAsync(
                taskId, labelId);

        if (assignment is null)
        {
            throw new KeyNotFoundException(
                "This label is not assigned to the task.");
        }

        await taskLabelRepository.RemoveAsync(assignment);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureTaskExistsAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId, taskId);

        if (task is null)
        {
            throw new KeyNotFoundException(
                "Task was not found in this project.");
        }
    }

    private static TaskLabelResponseDto MapToResponse(
        TaskLabel assignment,
        Label label)
    {
        return new TaskLabelResponseDto
        {
            Id = assignment.Id,
            TaskId = assignment.TaskId,
            LabelId = assignment.LabelId,
            LabelName = label.Name,
            Color = label.Color
        };
    }
}
