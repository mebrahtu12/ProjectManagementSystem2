
using ProjectManagement.Application.DTOs.ProjectMilestones;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectMilestoneService(
    IProjectMilestoneRepository milestoneRepository,
    IProjectRepository projectRepository,
    IProjectPhaseRepository phaseRepository,
    IUnitOfWork unitOfWork) : IProjectMilestoneService
{
    private static readonly string[] AllowedStatuses =
    {
        "Planned",
        "InProgress",
        "Completed",
        "Blocked"
    };

    public async Task<ProjectMilestoneResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectMilestoneDto dto)
    {
        var project = await GetProjectOrThrow(
            organizationId, projectId);

        EnsureProjectEditable(project);

        var phase = await GetPhaseOrThrow(projectId, dto.PhaseId);

        ValidateDueDate(phase, dto.DueDate);
        ValidateStatus(dto.Status);

        var milestone = new ProjectMilestone
        {
            ProjectId = projectId,
            PhaseId = phase.Id,
            Name = dto.Name.Trim(),
            DueDate = dto.DueDate,
            Status = NormalizeStatus(dto.Status)
        };

        await milestoneRepository.AddAsync(milestone);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(milestone);
    }

    public async Task<IReadOnlyList<ProjectMilestoneResponseDto>>
        GetAllAsync(Guid organizationId, Guid projectId)
    {
        await GetProjectOrThrow(organizationId, projectId);

        var milestones =
            await milestoneRepository.GetByProjectIdAsync(projectId);

        return milestones.Select(MapToResponse).ToList();
    }

    public async Task<ProjectMilestoneResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId)
    {
        await GetProjectOrThrow(organizationId, projectId);

        var milestone = await GetMilestoneOrThrow(
            projectId, milestoneId);

        return MapToResponse(milestone);
    }

    public async Task<ProjectMilestoneResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        UpdateProjectMilestoneDto dto)
    {
        var project = await GetProjectOrThrow(
            organizationId, projectId);

        EnsureProjectEditable(project);

        var milestone = await GetMilestoneOrThrow(
            projectId, milestoneId);

        var phase = await GetPhaseOrThrow(projectId, dto.PhaseId);

        ValidateDueDate(phase, dto.DueDate);
        ValidateStatus(dto.Status);

        milestone.Name = dto.Name.Trim();
        milestone.PhaseId = phase.Id;
        milestone.DueDate = dto.DueDate;
        milestone.Status = NormalizeStatus(dto.Status);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(milestone);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId)
    {
        var project = await GetProjectOrThrow(
            organizationId, projectId);

        EnsureProjectEditable(project);

        var milestone = await GetMilestoneOrThrow(
            projectId, milestoneId);

        if (await milestoneRepository.HasDeliverablesAsync(milestoneId))
        {
            throw new InvalidOperationException(
                "This milestone has deliverables. Delete or reassign them before deleting the milestone.");
        }

        await milestoneRepository.RemoveAsync(milestone);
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

    private async Task<ProjectPhase> GetPhaseOrThrow(
        Guid projectId,
        Guid phaseId)
    {
        var phase = await phaseRepository.GetByIdAndProjectAsync(
            projectId, phaseId);

        if (phase == null)
            throw new KeyNotFoundException(
                "The selected phase does not belong to this project.");

        return phase;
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

    private static void ValidateDueDate(
        ProjectPhase phase,
        DateOnly dueDate)
    {
        if (dueDate < phase.StartDate || dueDate > phase.EndDate)
        {
            throw new ArgumentException(
                "Milestone due date must fall within its phase dates.");
        }
    }

    private static void ValidateStatus(string status)
    {
        if (!AllowedStatuses.Contains(
            status.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid milestone status. Allowed: Planned, InProgress, Completed, Blocked.");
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
                "Milestones cannot be changed in an archived or completed project.");
        }
    }

    private static ProjectMilestoneResponseDto MapToResponse(
        ProjectMilestone milestone)
    {
        return new ProjectMilestoneResponseDto
        {
            Id = milestone.Id,
            ProjectId = milestone.ProjectId,
            PhaseId = milestone.PhaseId,
            Name = milestone.Name,
            DueDate = milestone.DueDate,
            Status = milestone.Status
        };
    }
}

