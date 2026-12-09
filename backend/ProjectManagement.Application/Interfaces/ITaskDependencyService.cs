
using ProjectManagement.Application.DTOs.TaskDependencies;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskDependencyService
{
    Task<TaskDependencyResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateTaskDependencyDto dto);

    Task<IReadOnlyList<TaskDependencyResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<TaskDependencyResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid dependencyId);

    Task<TaskDependencyResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid dependencyId,
        UpdateTaskDependencyDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid dependencyId);
}
