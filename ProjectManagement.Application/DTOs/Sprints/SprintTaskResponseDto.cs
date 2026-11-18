
namespace ProjectManagement.Application.DTOs.Sprints;

public class SprintTaskResponseDto
{
    public Guid Id { get; set; }
    public Guid SprintId { get; set; }
    public Guid TaskId { get; set; }
    public DateTimeOffset AddedAt { get; set; }
}
