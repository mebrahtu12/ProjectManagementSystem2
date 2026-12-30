using Microsoft.AspNetCore.Identity;
using ProjectManagement.Application.DTOs.Settings;
using ProjectManagement.Application.DTOs.Users;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Mappings;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class SettingsService(
    IUserRepository userRepository,
    IOrganizationRepository organizationRepository,
    IOrganizationMemberRepository memberRepository,
    IOrganizationAuthorizationService authorizationService,
    ISettingsRepository settingsRepository,
    IPasswordHasher<User> passwordHasher,
    IUnitOfWork unitOfWork) : ISettingsService
{
    private static readonly string[] LandingPages =
        ["Overview", "Projects", "People", "Notifications", "Settings"];
    private static readonly string[] DateFormats =
        ["yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "dd MMM yyyy"];
    private static readonly string[] WeekDays =
        ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    public async Task<UserResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
    {
        var user = await RequireUserAsync(userId);
        user.FullName = dto.FullName.Trim();
        user.AvatarUrl = string.IsNullOrWhiteSpace(dto.AvatarUrl) ? null : dto.AvatarUrl.Trim();
        user.Timezone = dto.Timezone.Trim();
        await userRepository.UpdateAsync(user);
        await unitOfWork.SaveChangesAsync();
        return user.ToResponseDto();
    }

    public async Task<SecuritySettingsDto> GetSecurityAsync(Guid userId)
    {
        var user = await RequireUserAsync(userId);
        return new SecuritySettingsDto
        {
            Email = user.Email,
            Status = user.Status,
            PasswordChangedAt = user.PasswordChangedAt,
            SessionVersion = user.SessionVersion
        };
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
    {
        var user = await RequireUserAsync(userId);
        VerifyPassword(user, dto.CurrentPassword);
        if (dto.NewPassword != dto.ConfirmPassword)
            throw new ArgumentException("New password and confirmation do not match.");
        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.NewPassword)
            != PasswordVerificationResult.Failed)
            throw new ArgumentException("New password must be different from the current password.");

        user.PasswordHash = passwordHasher.HashPassword(user, dto.NewPassword);
        user.PasswordChangedAt = DateTimeOffset.UtcNow;
        user.SessionVersion++;
        await userRepository.UpdateAsync(user);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task RevokeSessionsAsync(Guid userId, string currentPassword)
    {
        var user = await RequireUserAsync(userId);
        VerifyPassword(user, currentPassword);
        user.SessionVersion++;
        await userRepository.UpdateAsync(user);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<NotificationPreferencesDto> GetNotificationPreferencesAsync(Guid userId)
    {
        var user = await RequireUserAsync(userId);
        return new NotificationPreferencesDto
        {
            ApprovalRequests = user.NotifyApprovalRequests,
            SentBack = user.NotifySentBack,
            Confirmed = user.NotifyConfirmed
        };
    }

    public async Task<NotificationPreferencesDto> UpdateNotificationPreferencesAsync(
        Guid userId, NotificationPreferencesDto dto)
    {
        var user = await RequireUserAsync(userId);
        user.NotifyApprovalRequests = dto.ApprovalRequests;
        user.NotifySentBack = dto.SentBack;
        user.NotifyConfirmed = dto.Confirmed;
        await userRepository.UpdateAsync(user);
        await unitOfWork.SaveChangesAsync();
        return dto;
    }

    public async Task<PersonalPreferencesDto> GetPersonalPreferencesAsync(Guid userId)
    {
        var user = await RequireUserAsync(userId);
        return new PersonalPreferencesDto
        {
            DefaultLandingPage = user.DefaultLandingPage,
            DateFormat = user.DateFormat,
            TimeFormat = user.TimeFormat
        };
    }

    public async Task<PersonalPreferencesDto> UpdatePersonalPreferencesAsync(
        Guid userId, PersonalPreferencesDto dto)
    {
        if (!LandingPages.Contains(dto.DefaultLandingPage, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a valid default landing page.");
        if (!DateFormats.Contains(dto.DateFormat))
            throw new ArgumentException("Choose a valid date format.");
        if (dto.TimeFormat is not ("12h" or "24h"))
            throw new ArgumentException("Choose 12h or 24h time format.");

        var user = await RequireUserAsync(userId);
        user.DefaultLandingPage = LandingPages.First(
            x => string.Equals(x, dto.DefaultLandingPage, StringComparison.OrdinalIgnoreCase));
        user.DateFormat = dto.DateFormat;
        user.TimeFormat = dto.TimeFormat;
        await userRepository.UpdateAsync(user);
        await unitOfWork.SaveChangesAsync();
        return await GetPersonalPreferencesAsync(userId);
    }

    public async Task<WorkspaceDefaultsDto> GetWorkspaceDefaultsAsync(Guid organizationId, Guid userId)
    {
        await RequireMemberAsync(organizationId, userId);
        var settings = await GetSettingsOrDefaultAsync(organizationId);
        return MapWorkspace(settings, await CanManageAsync(organizationId, userId));
    }

    public async Task<WorkspaceDefaultsDto> UpdateWorkspaceDefaultsAsync(
        Guid organizationId, Guid userId, WorkspaceDefaultsDto dto)
    {
        await RequireManagerAsync(organizationId, userId);
        var days = dto.WorkingDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (days.Length == 0 || days.Any(day => !WeekDays.Contains(day, StringComparer.OrdinalIgnoreCase)))
            throw new ArgumentException("Working days must be valid weekday names separated by commas.");
        if (!WeekDays.Contains(dto.WeekStart, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a valid week start day.");

        var settings = await GetOrCreateSettingsAsync(organizationId);
        settings.Timezone = dto.Timezone.Trim();
        settings.WeekStart = WeekDays.First(x => string.Equals(x, dto.WeekStart, StringComparison.OrdinalIgnoreCase));
        settings.WorkingDays = string.Join(",", days.Select(day =>
            WeekDays.First(x => string.Equals(x, day, StringComparison.OrdinalIgnoreCase))).Distinct());
        settings.DefaultSprintLengthDays = dto.DefaultSprintLengthDays;
        settings.UpdatedAt = DateTimeOffset.UtcNow;
        await unitOfWork.SaveChangesAsync();
        return MapWorkspace(settings, true);
    }

    public async Task<ProjectDefaultsDto> GetProjectDefaultsAsync(Guid organizationId, Guid userId)
    {
        await RequireMemberAsync(organizationId, userId);
        var settings = await GetSettingsOrDefaultAsync(organizationId);
        return MapProject(settings, await CanManageAsync(organizationId, userId));
    }

    public async Task<ProjectDefaultsDto> UpdateProjectDefaultsAsync(
        Guid organizationId, Guid userId, ProjectDefaultsDto dto)
    {
        await RequireManagerAsync(organizationId, userId);
        ValidateDefaultLines(dto.DefaultTaskStatuses, 3, "task status");
        ValidateDefaultLines(dto.DefaultTaskPriorities, 2, "task priority");
        if (!string.IsNullOrWhiteSpace(dto.DefaultLabels))
            ValidateDefaultLines(dto.DefaultLabels, 2, "label");

        var settings = await GetOrCreateSettingsAsync(organizationId);
        settings.DefaultTaskStatuses = NormalizeLines(dto.DefaultTaskStatuses);
        settings.DefaultTaskPriorities = NormalizeLines(dto.DefaultTaskPriorities);
        settings.DefaultLabels = NormalizeLines(dto.DefaultLabels);
        settings.UpdatedAt = DateTimeOffset.UtcNow;
        await unitOfWork.SaveChangesAsync();
        return MapProject(settings, true);
    }

    public async Task DeactivateOrganizationAsync(
        Guid organizationId, Guid userId, ConfirmDangerActionDto dto)
    {
        var organization = await RequireOwnerAsync(organizationId, userId);
        await VerifyDangerConfirmationAsync(userId, dto, organization.Name);
        if (!string.Equals(organization.Status, "Active", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("This organization is already deactivated.");
        organization.Status = "Inactive";
        await organizationRepository.UpdateAsync(organization);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task ReactivateOrganizationAsync(
        Guid organizationId, Guid userId, ConfirmDangerActionDto dto)
    {
        var organization = await RequireOwnerAsync(organizationId, userId);
        await VerifyDangerConfirmationAsync(userId, dto, organization.Name);
        if (string.Equals(organization.Status, "Active", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("This organization is already active.");
        organization.Status = "Active";
        await organizationRepository.UpdateAsync(organization);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<object> ExportOrganizationAsync(
        Guid organizationId, Guid userId, ConfirmDangerActionDto dto)
    {
        var organization = await RequireOwnerAsync(organizationId, userId);
        await VerifyDangerConfirmationAsync(userId, dto, organization.Name);
        return await settingsRepository.BuildOrganizationExportAsync(organizationId);
    }

    public async Task DeleteOrganizationAsync(
        Guid organizationId, Guid userId, ConfirmDangerActionDto dto)
    {
        var organization = await RequireOwnerAsync(organizationId, userId);
        await VerifyDangerConfirmationAsync(userId, dto, organization.Name);
        await settingsRepository.DeleteOrganizationDataAsync(organizationId);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task LeaveOrganizationAsync(
        Guid organizationId, Guid userId, ConfirmDangerActionDto dto)
    {
        var organization = await organizationRepository.GetByIdAsync(organizationId)
            ?? throw new KeyNotFoundException("Organization not found.");
        await RequireMemberAsync(organizationId, userId);
        if (await authorizationService.HasOrganizationRoleAsync(organizationId, userId, "Owner"))
            throw new UnauthorizedAccessException(
                "The Owner cannot leave the organization. Deactivate or delete it from Danger zone instead.");
        await VerifyDangerConfirmationAsync(userId, dto, organization.Name);
        await settingsRepository.LeaveOrganizationAsync(organizationId, userId);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<User> RequireUserAsync(Guid userId) =>
        await userRepository.GetByIdAsync(userId)
        ?? throw new KeyNotFoundException("User not found.");

    private async Task RequireMemberAsync(Guid organizationId, Guid userId)
    {
        var organization = await organizationRepository.GetByIdAsync(organizationId)
            ?? throw new KeyNotFoundException("Organization not found.");
        if (await memberRepository.GetByOrganizationAndUserAsync(organizationId, userId) is null)
            throw new UnauthorizedAccessException("You are not a member of this organization.");
        // Deactivated organization: only the Owner keeps Settings access
        // (Danger zone export/reactivate/delete use RequireOwnerAsync).
        if (!string.Equals(organization.Status, "Active", StringComparison.OrdinalIgnoreCase) &&
            !await authorizationService.HasOrganizationRoleAsync(organizationId, userId, "Owner"))
            throw new UnauthorizedAccessException(
                "This organization is deactivated. Only its Owner can open it and reactivate it.");
    }

    private Task<bool> CanManageAsync(Guid organizationId, Guid userId) =>
        authorizationService.HasOrganizationRoleAsync(organizationId, userId, "Owner", "Admin");

    private async Task RequireManagerAsync(Guid organizationId, Guid userId)
    {
        await RequireMemberAsync(organizationId, userId);
        if (!await CanManageAsync(organizationId, userId))
            throw new UnauthorizedAccessException("Only the Owner or Admin can change these defaults.");
    }

    private async Task<Organization> RequireOwnerAsync(Guid organizationId, Guid userId)
    {
        var organization = await organizationRepository.GetByIdAsync(organizationId)
            ?? throw new KeyNotFoundException("Organization not found.");
        if (!await authorizationService.HasOrganizationRoleAsync(organizationId, userId, "Owner"))
            throw new UnauthorizedAccessException("Only the organization Owner can use Danger zone.");
        return organization;
    }

    // Read path: never writes. Returns built-in defaults until an
    // Owner/Admin saves workspace or project defaults the first time.
    private async Task<OrganizationSettings> GetSettingsOrDefaultAsync(Guid organizationId) =>
        await settingsRepository.GetOrganizationSettingsAsync(organizationId)
        ?? new OrganizationSettings { OrganizationId = organizationId };

    private async Task<OrganizationSettings> GetOrCreateSettingsAsync(Guid organizationId)
    {
        var settings = await settingsRepository.GetOrganizationSettingsAsync(organizationId);
        if (settings is not null) return settings;
        settings = new OrganizationSettings { OrganizationId = organizationId };
        await settingsRepository.AddOrganizationSettingsAsync(settings);
        await unitOfWork.SaveChangesAsync();
        return settings;
    }

    private void VerifyPassword(User user, string password)
    {
        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
            == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Current password is incorrect.");
    }

    private async Task VerifyDangerConfirmationAsync(
        Guid userId, ConfirmDangerActionDto dto, string organizationName)
    {
        if (!string.Equals(dto.Confirmation.Trim(), organizationName, StringComparison.Ordinal))
            throw new ArgumentException($"Type the organization name exactly: {organizationName}");
        VerifyPassword(await RequireUserAsync(userId), dto.CurrentPassword);
    }

    private static void ValidateDefaultLines(string value, int parts, string label)
    {
        var lines = value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (lines.Length == 0)
            throw new ArgumentException($"Add at least one default {label}.");
        foreach (var line in lines)
        {
            var fields = line.Split('|', StringSplitOptions.TrimEntries);
            if (fields.Length != parts || fields.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException(
                    $"Each default {label} line must contain {parts} values separated by |.");
        }
        var names = lines.Select(line => line.Split('|')[0].Trim()).ToList();
        if (names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Count)
            throw new ArgumentException($"Default {label} names must be unique.");
    }

    private static string NormalizeLines(string value) => string.Join("\n",
        value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    private static WorkspaceDefaultsDto MapWorkspace(OrganizationSettings s, bool canEdit) => new()
    {
        Timezone = s.Timezone,
        WeekStart = s.WeekStart,
        WorkingDays = s.WorkingDays,
        DefaultSprintLengthDays = s.DefaultSprintLengthDays,
        CanEdit = canEdit
    };

    private static ProjectDefaultsDto MapProject(OrganizationSettings s, bool canEdit) => new()
    {
        DefaultTaskStatuses = s.DefaultTaskStatuses,
        DefaultTaskPriorities = s.DefaultTaskPriorities,
        DefaultLabels = s.DefaultLabels,
        CanEdit = canEdit
    };
}
