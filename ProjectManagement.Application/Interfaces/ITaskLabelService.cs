
using ProjectManagement.Application.DTOs.TaskLabels;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskLabelService
{
    Task<IReadOnlyList<TaskLabelResponseDto>> GetByTaskAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId);

    Task<TaskLabelResponseDto> AssignAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid labelId);

    Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid labelId);
}

