using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ResourcePermissions;

public class UpdateResourcePermissionDto
{
    [Required]
    [RegularExpression("^(Read|Write|Admin)$")]
    public string AccessLevel { get; set; } = string.Empty;
}
