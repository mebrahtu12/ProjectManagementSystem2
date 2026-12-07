namespace ProjectManagement.Application.DTOs.ProjectBaselines;

public class ProjectBaselineResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid CreatedById { get; set; }
    public DateTimeOffset CapturedAt { get; set; }
}
