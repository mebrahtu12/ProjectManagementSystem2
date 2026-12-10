using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.TaskStatuses;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/task-statuses")]
public class TaskStatusesController(
    ITaskStatusService statusService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateTaskStatusDto dto)
    {
        var result = await statusService.CreateAsync(id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id, projectId, statusId = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(Guid id, Guid projectId)
    {
        var result = await statusService.GetAllAsync(id, projectId);
        return Ok(result);
    }

    [HttpGet("{statusId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid statusId)
    {
        var result = await statusService.GetByIdAsync(
            id, projectId, statusId);

        return Ok(result);
    }

    [HttpPut("{statusId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid statusId,
        [FromBody] UpdateTaskStatusDto dto)
    {
        var result = await statusService.UpdateAsync(
            id, projectId, statusId, dto);

        return Ok(result);
    }

    [HttpDelete("{statusId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid statusId)
    {
        await statusService.DeleteAsync(id, projectId, statusId);
        return NoContent();
    }
}
