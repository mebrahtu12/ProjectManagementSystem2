namespace ProjectManagement.Application.DTOs.ApiKeys;

public class CreatedApiKeyResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; set; }

    public List<string> Scopes { get; set; } = new();
}
