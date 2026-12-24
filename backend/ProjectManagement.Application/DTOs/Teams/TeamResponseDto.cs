namespace ProjectManagement.Application.DTOs.Teams;

public class TeamResponseDto
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public Guid? ProjectId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}
