
namespace ProjectManagement.Application.DTOs.ProjectMilestones;

public class ProjectMilestoneResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid PhaseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}

