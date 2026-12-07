namespace ProjectManagement.Application.DTOs.SprintReports;

public class SprintReportResponseDto
{
    public Guid Id { get; set; }
    public Guid SprintId { get; set; }
    public decimal CommittedPoints { get; set; }
    public decimal CompletedPoints { get; set; }
    public decimal Velocity { get; set; }
    public DateTimeOffset GeneratedAt { get; set; }
}
