using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ResourcePermissions;

public class CreateResourcePermissionDto
{
    [Required]
    [StringLength(50)]
    public string ResourceType { get; set; } = string.Empty;

    [Required]
    public Guid ResourceId { get; set; }

    [Required]
    [RegularExpression("^(Read|Write|Delete)$")]
    public string AccessLevel { get; set; } = "Read";

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public Guid TeamId { get; set; }
}
