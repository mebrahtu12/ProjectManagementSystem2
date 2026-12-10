
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Sprints;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/sprints")]
public class SprintsController(ISprintService sprintService)
    : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        CreateSprintDto dto)
    {
        var result = await sprintService.CreateAsync(
            id, projectId, dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await sprintService.GetAllAsync(
            id, projectId);

        return Ok(result);
    }

    [HttpGet("{sprintId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid sprintId)
    {
        var result = await sprintService.GetByIdAsync(
            id, projectId, sprintId);

        return Ok(result);
    }

    [HttpPut("{sprintId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid sprintId,
        UpdateSprintDto dto)
    {
        var result = await sprintService.UpdateAsync(
            id, projectId, sprintId, dto);

        return Ok(result);
    }

    [HttpPatch("{sprintId:guid}/status")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        Guid projectId,
        Guid sprintId,
        UpdateSprintStatusDto dto)
    {
        var result = await sprintService.UpdateStatusAsync(
            id, projectId, sprintId, dto);

        return Ok(result);
    }

    [HttpDelete("{sprintId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid sprintId)
    {
        await sprintService.DeleteAsync(id, projectId, sprintId);
        return NoContent();
    }
}
