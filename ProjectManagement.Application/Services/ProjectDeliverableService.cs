
using ProjectManagement.Application.DTOs.ProjectDeliverables;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectDeliverableService(
    IProjectDeliverableRepository deliverableRepository,
    IProjectMilestoneRepository milestoneRepository,
    IProjectRepository projectRepository,
    IProjectPhaseRepository phaseRepository,
    IUnitOfWork unitOfWork) : IProjectDeliverableService
{
    private static readonly string[] AllowedStatuses =
    {
        "Pending",
        "InProgress",
        "Completed",
        "Blocked"
    };

    public async Task<ProjectDeliverableResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        CreateProjectDeliverableDto dto)
    {
        var project = await GetProjectOrThrow(
            organizationId, projectId);

        EnsureProjectEditable(project);

        var milestone = await GetMilestoneOrThrow(
            projectId, milestoneId);

        await ValidateDueDate(milestone, dto.DueDate);
        ValidateStatus(dto.Status);

        var deliverable = new ProjectDeliverable
        {
            ProjectId = projectId,
            MilestoneId = milestoneId,
            Name = dto.Name.Trim(),
            DueDate = dto.DueDate,
            Status = NormalizeStatus(dto.Status)
        };

        await deliverableRepository.AddAsync(deliverable);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(deliverable);
    }

    public async Task<IReadOnlyList<ProjectDeliverableResponseDto>>
        GetAllAsync(
            Guid organizationId,
            Guid projectId,
            Guid milestoneId)
    {
        await GetProjectOrThrow(organizationId, projectId);
        await GetMilestoneOrThrow(projectId, milestoneId);

        var deliverables =
            await deliverableRepository.GetByMilestoneIdAsync(milestoneId);

        return deliverables.Select(MapToResponse).ToList();
    }

    public async Task<ProjectDeliverableResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId)
    {
        await GetProjectOrThrow(organizationId, projectId);
        await GetMilestoneOrThrow(projectId, milestoneId);

        var deliverable = await GetDeliverableOrThrow(
            milestoneId, deliverableId);

        return MapToResponse(deliverable);
    }

    public async Task<ProjectDeliverableResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId,
        UpdateProjectDeliverableDto dto)
    {
        var project = await GetProjectOrThrow(
            organizationId, projectId);

        EnsureProjectEditable(project);

        var milestone = await GetMilestoneOrThrow(
            projectId, milestoneId);

        var deliverable = await GetDeliverableOrThrow(
            milestoneId, deliverableId);

        await ValidateDueDate(milestone, dto.DueDate);
        ValidateStatus(dto.Status);

        deliverable.Name = dto.Name.Trim();
        deliverable.DueDate = dto.DueDate;
        deliverable.Status = NormalizeStatus(dto.Status);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(deliverable);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId)
    {
        var project = await GetProjectOrThrow(
            organizationId, projectId);

        EnsureProjectEditable(project);

        await GetMilestoneOrThrow(projectId, milestoneId);

        var deliverable = await GetDeliverableOrThrow(
            milestoneId, deliverableId);

        await deliverableRepository.RemoveAsync(deliverable);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Project> GetProjectOrThrow(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

        if (project == null)
            throw new KeyNotFoundException("Project not found.");

        return project;
    }

    private async Task<ProjectMilestone> GetMilestoneOrThrow(
        Guid projectId,
        Guid milestoneId)
    {
        var milestone =
            await milestoneRepository.GetByIdAndProjectAsync(
                projectId, milestoneId);

        if (milestone == null)
            throw new KeyNotFoundException("Milestone not found.");

        return milestone;
    }

    private async Task<ProjectDeliverable> GetDeliverableOrThrow(
        Guid milestoneId,
        Guid deliverableId)
    {
        var deliverable =
            await deliverableRepository.GetByIdAndMilestoneAsync(
                milestoneId, deliverableId);

        if (deliverable == null)
            throw new KeyNotFoundException(
                "Deliverable not found.");

        return deliverable;
    }

    private async Task ValidateDueDate(
        ProjectMilestone milestone,
        DateOnly dueDate)
    {
        if (dueDate > milestone.DueDate)
        {
            throw new ArgumentException(
                "Deliverable due date cannot be later than its milestone due date.");
        }

        var phase = await phaseRepository.GetByIdAndProjectAsync(
            milestone.ProjectId, milestone.PhaseId);

        if (phase == null)
            throw new InvalidOperationException(
                "The milestone's project phase could not be found.");

        if (dueDate < phase.StartDate)
        {
            throw new ArgumentException(
                "Deliverable due date cannot be earlier than its phase start date.");
        }
    }

    private static void ValidateStatus(string status)
    {
        if (!AllowedStatuses.Contains(
            status.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid deliverable status. Allowed: Pending, InProgress, Completed, Blocked.");
        }
    }

    private static string NormalizeStatus(string status)
    {
        return AllowedStatuses.First(
            s => s.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static void EnsureProjectEditable(Project project)
    {
        if (project.Status == "Archived" ||
            project.Status == "Completed")
        {
            throw new InvalidOperationException(
                "Deliverables cannot be changed in an archived or completed project.");
        }
    }

    private static ProjectDeliverableResponseDto MapToResponse(
        ProjectDeliverable deliverable)
    {
        return new ProjectDeliverableResponseDto
        {
            Id = deliverable.Id,
            ProjectId = deliverable.ProjectId,
            MilestoneId = deliverable.MilestoneId,
            Name = deliverable.Name,
            Status = deliverable.Status,
            DueDate = deliverable.DueDate
        };
    }
}

