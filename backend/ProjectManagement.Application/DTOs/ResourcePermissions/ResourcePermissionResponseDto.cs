namespace ProjectManagement.Application.DTOs.ResourcePermissions;

public class ResourcePermissionResponseDto
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public string ResourceType { get; set; } = string.Empty;

    public Guid ResourceId { get; set; }

    public string AccessLevel { get; set; } = string.Empty;

    public Guid UserId { get; set; }

    public Guid TeamId { get; set; }
}
