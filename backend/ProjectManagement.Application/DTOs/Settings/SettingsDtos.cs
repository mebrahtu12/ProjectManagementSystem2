using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Settings;

public class UpdateProfileDto
{
    [Required, MinLength(3), MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
    [MaxLength(500)]
    public string? AvatarUrl { get; set; }
    [Required, MaxLength(100)]
    public string Timezone { get; set; } = string.Empty;
}

public class ChangePasswordDto
{
    [Required] public string CurrentPassword { get; set; } = string.Empty;
    [Required, MinLength(8), MaxLength(128)]
    public string NewPassword { get; set; } = string.Empty;
    [Required] public string ConfirmPassword { get; set; } = string.Empty;
}

public class SecuritySettingsDto
{
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? PasswordChangedAt { get; set; }
    public int SessionVersion { get; set; }
}

public class NotificationPreferencesDto
{
    public bool ApprovalRequests { get; set; } = true;
    public bool SentBack { get; set; } = true;
    public bool Confirmed { get; set; } = true;
}

public class PersonalPreferencesDto
{
    [Required, MaxLength(30)] public string DefaultLandingPage { get; set; } = "Projects";
    [Required, MaxLength(20)] public string DateFormat { get; set; } = "yyyy-MM-dd";
    [Required, MaxLength(10)] public string TimeFormat { get; set; } = "24h";
}

public class WorkspaceDefaultsDto
{
    [Required, MaxLength(100)] public string Timezone { get; set; } = "Africa/Addis_Ababa";
    [Required, MaxLength(20)] public string WeekStart { get; set; } = "Monday";
    [Required, MaxLength(200)] public string WorkingDays { get; set; } = "Monday,Tuesday,Wednesday,Thursday,Friday";
    [Range(1, 90)] public int DefaultSprintLengthDays { get; set; } = 14;
    public bool CanEdit { get; set; }
}

public class ProjectDefaultsDto
{
    [Required, MaxLength(4000)] public string DefaultTaskStatuses { get; set; } = string.Empty;
    [Required, MaxLength(4000)] public string DefaultTaskPriorities { get; set; } = string.Empty;
    [MaxLength(4000)] public string DefaultLabels { get; set; } = string.Empty;
    public bool CanEdit { get; set; }
}

public class ConfirmDangerActionDto
{
    [Required, MaxLength(200)] public string Confirmation { get; set; } = string.Empty;
    [Required] public string CurrentPassword { get; set; } = string.Empty;
}
