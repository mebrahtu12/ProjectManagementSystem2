using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.OrganizationMembers;

public class UpdateOrganizationMemberDto
{
    [RegularExpression(
        "^(Active|Inactive)$",
        ErrorMessage = "Status must be Active or Inactive.")]
    public string? Status { get; set; }

    [RegularExpression(
        "^(Admin|Member)$",
        ErrorMessage = "Role must be Admin or Member.")]
    public string? RoleName { get; set; }
}
