
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TeamMembers;

public class UpdateTeamMemberDto
{
    [RegularExpression("^(Member|Lead)$",
        ErrorMessage = "Role must be Member or Lead.")]
    public string? Role { get; set; }

    [RegularExpression("^(Active|Inactive)$",
        ErrorMessage = "Status must be Active or Inactive.")]
    public string? Status { get; set; }
}
