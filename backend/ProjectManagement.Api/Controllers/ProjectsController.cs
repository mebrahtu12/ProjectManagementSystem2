
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects")]
[Authorize]
public class ProjectsController(
    IProjectService projectService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        [FromBody] CreateProjectDto dto)
    {
        var userId = GetCurrentUserId();

        var result = await projectService.CreateAsync(id, userId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id, projectId = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(Guid id)
    {
        var result = await projectService.GetAllAsync(id, GetCurrentUserId());

        return Ok(result);
    }

    [HttpGet("{projectId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId)
    {
        var result =
            await projectService.GetByIdAsync(id, projectId, GetCurrentUserId());

        return Ok(result);
    }

    [HttpPut("{projectId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        [FromBody] UpdateProjectDto dto)
    {
        var result =
            await projectService.UpdateAsync(id, projectId, GetCurrentUserId(), dto);

        return Ok(result);
    }

    [HttpDelete("{projectId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Archive(
        Guid id,
        Guid projectId)
    {
        await projectService.ArchiveAsync(id, projectId, GetCurrentUserId());

        return NoContent();
    }

    [HttpPost("{projectId:guid}/restore")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Restore(
        Guid id,
        Guid projectId)
    {
        var result = await projectService.RestoreAsync(
            id, projectId, GetCurrentUserId());

        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
            throw new UnauthorizedAccessException(
                "Invalid or missing user identity.");

        return parsedUserId;
    }
}
