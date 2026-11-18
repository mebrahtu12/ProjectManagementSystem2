
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectMembers;

public class UpdateProjectMemberDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Role { get; set; } = string.Empty;
}

