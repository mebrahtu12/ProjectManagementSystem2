using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectTeams;

public class CreateProjectTeamDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
}

public class AddProjectTeamMemberDto
{
    [Required]
    public Guid UserId { get; set; }
    [Required, RegularExpression("^(Lead|Member)$")]
    public string Role { get; set; } = "Member";
}

public class SetProjectTeamPermissionDto
{
    [Required, RegularExpression("^(Tasks|Planning|Sprints|Retrospectives|Members)$")]
    public string ResourceType { get; set; } = "Tasks";
    [Required, RegularExpression("^(Read|Write|Delete)$")]
    public string AccessLevel { get; set; } = "Read";
}

public class ProjectTeamMemberDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string ProjectRole { get; set; } = string.Empty;
}

public class ProjectTeamPermissionDto
{
    public Guid Id { get; set; }
    public string ResourceType { get; set; } = string.Empty;
    public string AccessLevel { get; set; } = string.Empty;
}

public class ProjectTeamDto
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public List<ProjectTeamMemberDto> Members { get; set; } = [];
    public List<ProjectTeamPermissionDto> Permissions { get; set; } = [];
}
