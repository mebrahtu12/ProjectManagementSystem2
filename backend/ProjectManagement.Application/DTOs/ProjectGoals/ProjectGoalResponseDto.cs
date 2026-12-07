namespace ProjectManagement.Application.DTOs.ProjectGoals;

public class ProjectGoalResponseDto
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Guid ParentId { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal TargetValue { get; set; }

    public decimal CurrentValue { get; set; }

    public decimal ProgressPercentage { get; set; }

    public DateOnly DueDate { get; set; }

    public string Status { get; set; } = string.Empty;
}
