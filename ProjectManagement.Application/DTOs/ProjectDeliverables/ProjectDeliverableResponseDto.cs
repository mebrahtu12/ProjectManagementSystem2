
namespace ProjectManagement.Application.DTOs.ProjectDeliverables;

public class ProjectDeliverableResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid MilestoneId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
}

