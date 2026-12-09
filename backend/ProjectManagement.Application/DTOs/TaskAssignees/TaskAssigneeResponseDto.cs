namespace ProjectManagement.Application.DTOs.TaskAssignees;

public class TaskAssigneeResponseDto
{
    public Guid Id { get; set; }

    public Guid TaskId { get; set; }

    public Guid ProjectMemberId { get; set; }

    public Guid UserId { get; set; }

    public DateTimeOffset AssignedAt { get; set; }
}
