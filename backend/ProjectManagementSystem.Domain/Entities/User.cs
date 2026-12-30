
namespace ProjectManagementSystem.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }

    public string Timezone { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    // Settings: account security and personal preferences.
    public int SessionVersion { get; set; } = 1;
    public DateTimeOffset? PasswordChangedAt { get; set; }
    public bool NotifyApprovalRequests { get; set; } = true;
    public bool NotifySentBack { get; set; } = true;
    public bool NotifyConfirmed { get; set; } = true;
    public string DefaultLandingPage { get; set; } = "Projects";
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string TimeFormat { get; set; } = "24h";

    public ICollection<OrganizationMember> OrganizationMemberships
    { get; set; } = new List<OrganizationMember>();
}
