using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.SsoConnections;

public class UpdateSsoConnectionDto
{
    [Required]
    [RegularExpression("^(OIDC|SAML)$",
        ErrorMessage = "Protocol must be OIDC or SAML.")]
    public string Protocol { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Domain { get; set; } = string.Empty;

    [Required]
    public string Config { get; set; } = string.Empty;
}
