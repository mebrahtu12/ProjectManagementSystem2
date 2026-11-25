namespace ProjectManagement.Application.DTOs.ApiKeys;

public class ApiKeyResponseDto
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<string> Scopes { get; set; } = new();

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset? LastUsedAt { get; set; }

    public Guid CreatedById { get; set; }
}
