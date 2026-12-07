namespace ProjectManagement.Application.DTOs.TaskWatchers;

public class TaskWatcherResponseDto
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
}
