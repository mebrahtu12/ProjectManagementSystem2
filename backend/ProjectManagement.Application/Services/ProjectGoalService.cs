using ProjectManagement.Application.DTOs.ProjectGoals;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectGoalService(
    IProjectGoalRepository goalRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : IProjectGoalService
{
    private static readonly string[] AllowedStatuses =
    {
        "Planned",
        "InProgress",
        "Completed",
        "Blocked"
    };

    public async Task<ProjectGoalResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectGoalDto dto)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project);
        ValidateGoalValues(dto.TargetValue, dto.CurrentValue);
        ValidateStatus(dto.Status);
        ValidateDueDate(project, dto.DueDate);

        var goalId = Guid.NewGuid();

        // A top-level goal references itself as its parent.
        var parentId = dto.ParentId ?? goalId;

        if (parentId != goalId)
        {
            var parent = await goalRepository.GetByIdAndProjectAsync(
                projectId,
                parentId);

            if (parent is null)
            {
                throw new KeyNotFoundException(
                    "The parent goal was not found in this project.");
            }
        }

        var goal = new ProjectGoal
        {
            Id = goalId,
            ProjectId = projectId,
            ParentId = parentId,
            Title = dto.Title.Trim(),
            TargetValue = dto.TargetValue,
            CurrentValue = dto.CurrentValue,
            DueDate = dto.DueDate,
            Status = NormalizeStatus(dto.Status)
        };

        await goalRepository.AddAsync(goal);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(goal);
    }

    public async Task<IReadOnlyList<ProjectGoalResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await GetProjectAsync(organizationId, projectId);

        var goals = await goalRepository.GetByProjectIdAsync(projectId);

        return goals.Select(MapToResponse).ToList();
    }

    public async Task<ProjectGoalResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId)
    {
        await GetProjectAsync(organizationId, projectId);

        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        return MapToResponse(goal);
    }

    public async Task<ProjectGoalResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId,
        UpdateProjectGoalDto dto)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project);
        ValidateGoalValues(dto.TargetValue, dto.CurrentValue);
        ValidateStatus(dto.Status);
        ValidateDueDate(project, dto.DueDate);

        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        goal.Title = dto.Title.Trim();
        goal.TargetValue = dto.TargetValue;
        goal.CurrentValue = dto.CurrentValue;
        goal.DueDate = dto.DueDate;
        goal.Status = NormalizeStatus(dto.Status);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(goal);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project);

        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        if (await goalRepository.HasChildrenAsync(goalId))
        {
            throw new InvalidOperationException(
                "This goal has child goals. Delete or reassign them first.");
        }

        await goalRepository.RemoveAsync(goal);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Project> GetProjectAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        return project;
    }

    private static void EnsureProjectCanBeModified(Project project)
    {
        if (project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Goals cannot be modified in completed or archived projects.");
        }
    }

    private static void ValidateGoalValues(
        decimal targetValue,
        decimal currentValue)
    {
        if (targetValue <= 0)
        {
            throw new ArgumentException(
                "Target value must be greater than zero.");
        }

        if (currentValue < 0)
        {
            throw new ArgumentException(
                "Current value cannot be negative.");
        }
    }

    private static void ValidateStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status) ||
            !AllowedStatuses.Contains(
                status.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid goal status. Use Planned, InProgress, Completed, or Blocked.");
        }
    }

    private static string NormalizeStatus(string status)
    {
        return AllowedStatuses.First(
            s => s.Equals(
                status.Trim(),
                StringComparison.OrdinalIgnoreCase));
    }

    private static void ValidateDueDate(Project project, DateOnly dueDate)
    {
        if (dueDate < project.StartDate || dueDate > project.DueDate)
        {
            throw new ArgumentException(
                "Goal due date must fall within the project's start date and due date.");
        }
    }

    private static ProjectGoalResponseDto MapToResponse(ProjectGoal goal)
    {
        var progress = goal.TargetValue > 0
            ? Math.Min(
                goal.CurrentValue / goal.TargetValue * 100,
                100)
            : 0;

        return new ProjectGoalResponseDto
        {
            Id = goal.Id,
            ProjectId = goal.ProjectId,
            ParentId = goal.ParentId,
            Title = goal.Title,
            TargetValue = goal.TargetValue,
            CurrentValue = goal.CurrentValue,
            ProgressPercentage = Math.Round(progress, 2),
            DueDate = goal.DueDate,
            Status = goal.Status
        };
    }
}
