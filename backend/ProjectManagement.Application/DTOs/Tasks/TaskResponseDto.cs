
namespace ProjectManagement.Application.DTOs.Tasks;

public class TaskResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid PhaseId { get; set; }
    public Guid MilestoneId { get; set; }
    public Guid ParentTaskId { get; set; }
    public Guid StatusId { get; set; }
    public Guid PriorityId { get; set; }
    public Guid ReporterId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public DateOnly DueDate { get; set; }

    public decimal Estimate { get; set; }
    public string SortKey { get; set; } = string.Empty;

    public bool IsParentTask { get; set; }
    public string ApprovalStage { get; set; } = "NotSubmitted";
    public Guid? SubmittedById { get; set; }
    public string ApprovalComment { get; set; } = string.Empty;
}
