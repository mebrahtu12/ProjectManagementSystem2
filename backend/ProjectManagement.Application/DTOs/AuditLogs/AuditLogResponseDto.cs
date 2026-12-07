namespace ProjectManagement.Application.DTOs.AuditLogs;

public class AuditLogResponseDto
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public Guid ActorId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string TargetType { get; set; } = string.Empty;

    public Guid TargetId { get; set; }

    public string Metadata { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}
