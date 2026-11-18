
namespace ProjectManagement.Application.DTOs.Sprints;

public class SprintResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Goal { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

