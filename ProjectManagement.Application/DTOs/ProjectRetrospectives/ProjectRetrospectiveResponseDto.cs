namespace ProjectManagement.Application.DTOs.ProjectRetrospectives;

public class ProjectRetrospectiveResponseDto
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Guid SprintId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public DateOnly HeldAt { get; set; }
}
