
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TeamMembers;

public class CreateTeamMemberDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Member|Lead)$",
        ErrorMessage = "Role must be Member or Lead.")]
    public string Role { get; set; } = "Member";
}

