namespace ProjectManagement.Application.DTOs.TaskPriorities;

public class TaskPriorityResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}
