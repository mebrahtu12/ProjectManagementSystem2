
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectMembers;

public class AddProjectMemberDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Role { get; set; } = "Member";
}
