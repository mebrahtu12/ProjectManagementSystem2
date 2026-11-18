
using ProjectManagement.Application.DTOs.WorkflowTransitions;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class WorkflowTransitionService(
    IWorkflowTransitionRepository transitionRepository,
    ITaskStatusRepository statusRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : IWorkflowTransitionService
{
    public async Task<WorkflowTransitionResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateWorkflowTransitionDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        await ValidateStatusesAsync(
            projectId,
            dto.FromStatusId,
            dto.ToStatusId);

        if (await transitionRepository.ExistsAsync(
            projectId,
            dto.FromStatusId,
            dto.ToStatusId))
        {
            throw new InvalidOperationException(
                "This workflow transition already exists.");
        }

        var transition = new WorkflowTransition
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            FromStatusId = dto.FromStatusId,
            ToStatusId = dto.ToStatusId,
            Conditions = dto.Conditions.Trim()
        };

        await transitionRepository.AddAsync(transition);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(transition);
    }

    public async Task<IReadOnlyList<WorkflowTransitionResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var transitions =
            await transitionRepository.GetByProjectIdAsync(projectId);

        return transitions.Select(MapToResponse).ToList();
    }

    public async Task<WorkflowTransitionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid transitionId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var transition =
            await transitionRepository.GetByIdAndProjectAsync(
                projectId,
                transitionId);

        if (transition is null)
        {
            throw new KeyNotFoundException(
                "Workflow transition was not found.");
        }

        return MapToResponse(transition);
    }

    public async Task<WorkflowTransitionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid transitionId,
        UpdateWorkflowTransitionDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var transition =
            await transitionRepository.GetByIdAndProjectAsync(
                projectId,
                transitionId);

        if (transition is null)
        {
            throw new KeyNotFoundException(
                "Workflow transition was not found.");
        }

        await ValidateStatusesAsync(
            projectId,
            dto.FromStatusId,
            dto.ToStatusId);

        if (await transitionRepository.ExistsAsync(
            projectId,
            dto.FromStatusId,
            dto.ToStatusId,
            transitionId))
        {
            throw new InvalidOperationException(
                "This workflow transition already exists.");
        }

        transition.FromStatusId = dto.FromStatusId;
        transition.ToStatusId = dto.ToStatusId;
        transition.Conditions = dto.Conditions.Trim();

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(transition);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid transitionId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var transition =
            await transitionRepository.GetByIdAndProjectAsync(
                projectId,
                transitionId);

        if (transition is null)
        {
            throw new KeyNotFoundException(
                "Workflow transition was not found.");
        }

        await transitionRepository.RemoveAsync(transition);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }
    }

    private async Task ValidateStatusesAsync(
        Guid projectId,
        Guid fromStatusId,
        Guid toStatusId)
    {
        if (fromStatusId == toStatusId)
        {
            throw new InvalidOperationException(
                "A workflow transition cannot move a status to itself.");
        }

        var fromStatus =
            await statusRepository.GetByIdAndProjectAsync(
                projectId,
                fromStatusId);

        if (fromStatus is null)
        {
            throw new KeyNotFoundException(
                "The source status was not found in this project.");
        }

        var toStatus =
            await statusRepository.GetByIdAndProjectAsync(
                projectId,
                toStatusId);

        if (toStatus is null)
        {
            throw new KeyNotFoundException(
                "The destination status was not found in this project.");
        }
    }

    private static WorkflowTransitionResponseDto MapToResponse(
        WorkflowTransition transition)
    {
        return new WorkflowTransitionResponseDto
        {
            Id = transition.Id,
            ProjectId = transition.ProjectId,
            FromStatusId = transition.FromStatusId,
            ToStatusId = transition.ToStatusId,
            Conditions = transition.Conditions
        };
    }
}

