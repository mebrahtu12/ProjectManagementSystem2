
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IWorkflowTransitionRepository
{
    Task AddAsync(WorkflowTransition transition);

    Task<IReadOnlyList<WorkflowTransition>> GetByProjectIdAsync(
        Guid projectId);

    Task<WorkflowTransition?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid transitionId);

    Task<bool> ExistsAsync(
        Guid projectId,
        Guid fromStatusId,
        Guid toStatusId,
        Guid? excludeTransitionId = null);

    Task RemoveAsync(WorkflowTransition transition);
}

