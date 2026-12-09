
using ProjectManagement.Application.DTOs.WorkflowTransitions;

namespace ProjectManagement.Application.Interfaces;

public interface IWorkflowTransitionService
{
    Task<WorkflowTransitionResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateWorkflowTransitionDto dto);

    Task<IReadOnlyList<WorkflowTransitionResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<WorkflowTransitionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid transitionId);

    Task<WorkflowTransitionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid transitionId,
        UpdateWorkflowTransitionDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid transitionId);
}
