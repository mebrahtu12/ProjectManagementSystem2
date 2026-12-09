namespace ProjectManagement.Application.DTOs.SsoConnections;

public class SsoConnectionResponseDto
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public string Protocol { get; set; } = string.Empty;

    public string Domain { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
