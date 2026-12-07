using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ApiKeys;

public class CreateApiKeyDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public List<string> Scopes { get; set; } = new();

    [Required]
    public DateTimeOffset ExpiresAt { get; set; }
}
