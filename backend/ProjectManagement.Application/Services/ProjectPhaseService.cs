
using ProjectManagement.Application.DTOs.ProjectPhases;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectPhaseService : IProjectPhaseService
{
    private readonly IProjectPhaseRepository _phaseRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectPhaseService(
        IProjectPhaseRepository phaseRepository,
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork)
    {
        _phaseRepository = phaseRepository;
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProjectPhaseResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectPhaseDto dto)
    {
        var project = await _projectRepository
            .GetByIdAndOrganizationAsync(organizationId, projectId);

        if (project is null)
            throw new KeyNotFoundException("Project not found.");

        ValidateDates(dto.StartDate, dto.EndDate,
            project.StartDate, project.DueDate);

        if (await _phaseRepository.ExistsBySortOrderAsync(
            projectId, dto.SortOrder))
        {
            throw new InvalidOperationException(
                "A phase with this sort order already exists.");
        }

        EnsureProjectCanBeModified(project.Status);

        var phase = new ProjectPhase
        {
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(), 
            SortOrder = dto.SortOrder,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };

        await _phaseRepository.AddAsync(phase);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(phase);
    }

    public async Task<IReadOnlyList<ProjectPhaseResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await GetProjectAsync(organizationId, projectId);

        var phases = await _phaseRepository.GetByProjectIdAsync(projectId);

        return phases.Select(MapToResponse).ToList();
    }

    public async Task<ProjectPhaseResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid phaseId)
    {
        await GetProjectAsync(organizationId, projectId);

        var phase = await GetPhaseAsync(projectId, phaseId);

        return MapToResponse(phase);
    }

    public async Task<ProjectPhaseResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid phaseId,
        UpdateProjectPhaseDto dto)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project.Status);

        var phase = await GetPhaseAsync(projectId, phaseId);

        ValidateDates(dto.StartDate, dto.EndDate,
            project.StartDate, project.DueDate);

        if (await _phaseRepository.ExistsBySortOrderAsync(
            projectId, dto.SortOrder, phaseId))
        {
            throw new InvalidOperationException(
                "A phase with this sort order already exists.");
        }

        phase.Name = dto.Name.Trim();
        phase.Description = dto.Description.Trim(); 
        phase.SortOrder = dto.SortOrder;
        phase.StartDate = dto.StartDate;
        phase.EndDate = dto.EndDate;

        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(phase);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid phaseId)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project.Status);

        var phase = await GetPhaseAsync(projectId, phaseId);

        if (await _phaseRepository.HasMilestonesAsync(phaseId))
        {
            throw new InvalidOperationException(
                "Cannot delete a phase that contains milestones.");
        }

        await _phaseRepository.RemoveAsync(phase);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Project> GetProjectAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await _projectRepository
            .GetByIdAndOrganizationAsync(organizationId, projectId);

        if (project is null)
            throw new KeyNotFoundException("Project not found.");

        return project;
    }

    private async Task<ProjectPhase> GetPhaseAsync(
        Guid projectId,
        Guid phaseId)
    {
        var phase = await _phaseRepository
            .GetByIdAndProjectAsync(projectId, phaseId);

        if (phase is null)
            throw new KeyNotFoundException("Project phase not found.");

        return phase;
    }

    private static void ValidateDates(
        DateOnly startDate,
        DateOnly endDate,
        DateOnly projectStartDate,
        DateOnly projectDueDate)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException(
                "Phase end date cannot be earlier than its start date.");
        }

        if (startDate < projectStartDate || endDate > projectDueDate)
        {
            throw new ArgumentException(
                "Phase dates must be within the project's date range.");
        }
    }

    private static void EnsureProjectCanBeModified(string status)
    {
        if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Completed or archived projects cannot be modified.");
        }
    }

    private static ProjectPhaseResponseDto MapToResponse(
        ProjectPhase phase)
    {
        return new ProjectPhaseResponseDto
        {
            Id = phase.Id,
            ProjectId = phase.ProjectId,
            Name = phase.Name,
            Description = phase.Description, 
            SortOrder = phase.SortOrder,
            StartDate = phase.StartDate,
            EndDate = phase.EndDate
        };
    }
}
