using ProjectManagement.Application.DTOs.Settings;
using ProjectManagement.Application.DTOs.Users;

namespace ProjectManagement.Application.Interfaces;

public interface ISettingsService
{
    Task<UserResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    Task<SecuritySettingsDto> GetSecurityAsync(Guid userId);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
    Task RevokeSessionsAsync(Guid userId, string currentPassword);
    Task<NotificationPreferencesDto> GetNotificationPreferencesAsync(Guid userId);
    Task<NotificationPreferencesDto> UpdateNotificationPreferencesAsync(Guid userId, NotificationPreferencesDto dto);
    Task<PersonalPreferencesDto> GetPersonalPreferencesAsync(Guid userId);
    Task<PersonalPreferencesDto> UpdatePersonalPreferencesAsync(Guid userId, PersonalPreferencesDto dto);
    Task<WorkspaceDefaultsDto> GetWorkspaceDefaultsAsync(Guid organizationId, Guid userId);
    Task<WorkspaceDefaultsDto> UpdateWorkspaceDefaultsAsync(Guid organizationId, Guid userId, WorkspaceDefaultsDto dto);
    Task<ProjectDefaultsDto> GetProjectDefaultsAsync(Guid organizationId, Guid userId);
    Task<ProjectDefaultsDto> UpdateProjectDefaultsAsync(Guid organizationId, Guid userId, ProjectDefaultsDto dto);
    Task DeactivateOrganizationAsync(Guid organizationId, Guid userId, ConfirmDangerActionDto dto);
    Task ReactivateOrganizationAsync(Guid organizationId, Guid userId, ConfirmDangerActionDto dto);
    Task<object> ExportOrganizationAsync(Guid organizationId, Guid userId, ConfirmDangerActionDto dto);
    Task DeleteOrganizationAsync(Guid organizationId, Guid userId, ConfirmDangerActionDto dto);
    Task LeaveOrganizationAsync(Guid organizationId, Guid userId, ConfirmDangerActionDto dto);
}
