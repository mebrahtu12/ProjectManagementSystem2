namespace ProjectManagement.Application.DTOs.BaselineItems;

public class BaselineItemResponseDto
{
    public Guid Id { get; set; }
    public Guid BaselineId { get; set; }
    public Guid TaskId { get; set; }
    public DateOnly PlannedStart { get; set; }
    public DateOnly PlannedEnd { get; set; }
    public decimal PlannedEffort { get; set; }
}
