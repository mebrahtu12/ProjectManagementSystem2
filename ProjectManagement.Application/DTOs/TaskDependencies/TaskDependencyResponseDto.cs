
namespace ProjectManagement.Application.DTOs.TaskDependencies;

public class TaskDependencyResponseDto
{
    public Guid Id { get; set; }
    public Guid PredecessorTaskId { get; set; }
    public Guid SuccessorTaskId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int LagMinutes { get; set; }
}

