namespace ProjectManagement.Application.DTOs.AuditLogs;

public class CreateAuditLogDto
{
    public Guid ActorId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string TargetType { get; set; } = string.Empty;

    public Guid TargetId { get; set; }

    public object? Metadata { get; set; }
}
