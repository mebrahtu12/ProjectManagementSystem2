namespace ProjectManagement.Application.DTOs.Organizations;

public class OrganizationMemberResponseDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTimeOffset JoinedAt { get; set; }

      public string RoleName { get; set; } = string.Empty;
}
