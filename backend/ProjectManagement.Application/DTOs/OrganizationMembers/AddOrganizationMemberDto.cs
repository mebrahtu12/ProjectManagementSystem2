using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.OrganizationMembers;

public class AddOrganizationMemberDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
        "^(Admin|Member)$",
        ErrorMessage = "Role must be either Admin or Member.")]
    public string RoleName { get; set; } = "Member";
}
