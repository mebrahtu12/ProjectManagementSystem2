namespace ProjectManagement.Application.DTOs.GoalTaskLinks;

public class GoalTaskLinkResponseDto
{
    public Guid Id { get; set; }

    public Guid GoalId { get; set; }

    public Guid TaskId { get; set; }

    public decimal Weight { get; set; }
}
