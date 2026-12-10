using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectBaselines;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/baselines")]
[Authorize]
public class ProjectBaselinesController(
    IProjectBaselineService baselineService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateProjectBaselineDto dto)
    {
        var userId = GetCurrentUserId();

        var result = await baselineService.CreateAsync(
            id, projectId, userId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id,
                projectId,
                baselineId = result.Id
            },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await baselineService.GetAllAsync(id, projectId);
        return Ok(result);
    }

    [HttpGet("{baselineId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid baselineId)
    {
        var result = await baselineService.GetByIdAsync(
            id, projectId, baselineId);

        return Ok(result);
    }

    [HttpPut("{baselineId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid baselineId,
        [FromBody] UpdateProjectBaselineDto dto)
    {
        var result = await baselineService.UpdateAsync(
            id, projectId, baselineId, dto);

        return Ok(result);
    }

    [HttpDelete("{baselineId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid baselineId)
    {
        await baselineService.DeleteAsync(id, projectId, baselineId);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is missing or invalid.");
        }

        return parsedUserId;
    }
}
