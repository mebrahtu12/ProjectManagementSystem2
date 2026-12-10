using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.SavedViews;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/saved-views")]
public class SavedViewsController(
    ISavedViewService savedViewService)
    : ControllerBase
{
    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            throw new UnauthorizedAccessException(
                "Invalid user identity.");
        }

        return parsedUserId;
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateSavedViewDto dto)
    {
        var result = await savedViewService.CreateAsync(
            id,
            projectId,
            GetCurrentUserId(),
            dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await savedViewService.GetAllAsync(
            id,
            projectId,
            GetCurrentUserId());

        return Ok(result);
    }

    [HttpGet("{savedViewId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid savedViewId)
    {
        var result = await savedViewService.GetByIdAsync(
            id,
            projectId,
            GetCurrentUserId(),
            savedViewId);

        return Ok(result);
    }

    [HttpPut("{savedViewId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid savedViewId,
        [FromBody] UpdateSavedViewDto dto)
    {
        var result = await savedViewService.UpdateAsync(
            id,
            projectId,
            GetCurrentUserId(),
            savedViewId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{savedViewId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid savedViewId)
    {
        await savedViewService.DeleteAsync(
            id,
            projectId,
            GetCurrentUserId(),
            savedViewId);

        return NoContent();
    }
}
