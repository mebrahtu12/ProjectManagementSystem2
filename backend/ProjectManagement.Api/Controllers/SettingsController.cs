using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.DTOs.Settings;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/settings")]
public class SettingsController(ISettingsService settingsService) : ControllerBase
{
    private Guid UserId => Guid.TryParse(
        User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id
        : throw new UnauthorizedAccessException("Invalid user identity.");

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto) =>
        Ok(await settingsService.UpdateProfileAsync(UserId, dto));

    [HttpGet("security")]
    public async Task<IActionResult> GetSecurity() =>
        Ok(await settingsService.GetSecurityAsync(UserId));

    [HttpPost("security/change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        await settingsService.ChangePasswordAsync(UserId, dto);
        return Ok(new { message = "Password changed. Sign in again with your new password." });
    }

    [HttpPost("security/revoke-sessions")]
    public async Task<IActionResult> RevokeSessions(ConfirmDangerActionDto dto)
    {
        // Confirmation field carries the typed word REVOKE from the UI.
        if (!string.Equals(dto.Confirmation.Trim(), "REVOKE", StringComparison.Ordinal))
            return BadRequest(new { message = "Type REVOKE to sign out all sessions." });
        await settingsService.RevokeSessionsAsync(UserId, dto.CurrentPassword);
        return Ok(new { message = "All sessions revoked. Sign in again." });
    }

    [HttpGet("notification-preferences")]
    public async Task<IActionResult> GetNotificationPreferences() =>
        Ok(await settingsService.GetNotificationPreferencesAsync(UserId));

    [HttpPut("notification-preferences")]
    public async Task<IActionResult> UpdateNotificationPreferences(NotificationPreferencesDto dto) =>
        Ok(await settingsService.UpdateNotificationPreferencesAsync(UserId, dto));

    [HttpGet("preferences")]
    public async Task<IActionResult> GetPreferences() =>
        Ok(await settingsService.GetPersonalPreferencesAsync(UserId));

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences(PersonalPreferencesDto dto) =>
        Ok(await settingsService.UpdatePersonalPreferencesAsync(UserId, dto));

    [HttpGet("/api/organizations/{organizationId:guid}/settings/workspace-defaults")]
    public async Task<IActionResult> GetWorkspaceDefaults(Guid organizationId) =>
        Ok(await settingsService.GetWorkspaceDefaultsAsync(organizationId, UserId));

    [HttpPut("/api/organizations/{organizationId:guid}/settings/workspace-defaults")]
    public async Task<IActionResult> UpdateWorkspaceDefaults(
        Guid organizationId, WorkspaceDefaultsDto dto) =>
        Ok(await settingsService.UpdateWorkspaceDefaultsAsync(organizationId, UserId, dto));

    [HttpGet("/api/organizations/{organizationId:guid}/settings/project-defaults")]
    public async Task<IActionResult> GetProjectDefaults(Guid organizationId) =>
        Ok(await settingsService.GetProjectDefaultsAsync(organizationId, UserId));

    [HttpPut("/api/organizations/{organizationId:guid}/settings/project-defaults")]
    public async Task<IActionResult> UpdateProjectDefaults(
        Guid organizationId, ProjectDefaultsDto dto) =>
        Ok(await settingsService.UpdateProjectDefaultsAsync(organizationId, UserId, dto));

    [HttpPost("/api/organizations/{organizationId:guid}/settings/deactivate")]
    public async Task<IActionResult> Deactivate(Guid organizationId, ConfirmDangerActionDto dto)
    {
        await settingsService.DeactivateOrganizationAsync(organizationId, UserId, dto);
        return Ok(new { message = "Organization deactivated." });
    }

    [HttpPost("/api/organizations/{organizationId:guid}/settings/reactivate")]
    public async Task<IActionResult> Reactivate(Guid organizationId, ConfirmDangerActionDto dto)
    {
        await settingsService.ReactivateOrganizationAsync(organizationId, UserId, dto);
        return Ok(new { message = "Organization reactivated." });
    }

    [HttpPost("/api/organizations/{organizationId:guid}/settings/export")]
    public async Task<IActionResult> Export(Guid organizationId, ConfirmDangerActionDto dto) =>
        Ok(await settingsService.ExportOrganizationAsync(organizationId, UserId, dto));

    [HttpDelete("/api/organizations/{organizationId:guid}/settings")]
    public async Task<IActionResult> Delete(Guid organizationId, [FromBody] ConfirmDangerActionDto dto)
    {
        await settingsService.DeleteOrganizationAsync(organizationId, UserId, dto);
        return Ok(new { message = "Organization deleted permanently." });
    }

    [HttpPost("/api/organizations/{organizationId:guid}/settings/leave")]
    public async Task<IActionResult> Leave(Guid organizationId, ConfirmDangerActionDto dto)
    {
        await settingsService.LeaveOrganizationAsync(organizationId, UserId, dto);
        return Ok(new { message = "You left the organization." });
    }
}
