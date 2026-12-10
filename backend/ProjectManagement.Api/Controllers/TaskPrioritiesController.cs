using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.TaskPriorities;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/task-priorities")]
public class TaskPrioritiesController(
    ITaskPriorityService priorityService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateTaskPriorityDto dto)
    {
        var result = await priorityService.CreateAsync(
            id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id, projectId, priorityId = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(Guid id, Guid projectId)
    {
        var result = await priorityService.GetAllAsync(id, projectId);
        return Ok(result);
    }

    [HttpGet("{priorityId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid priorityId)
    {
        var result = await priorityService.GetByIdAsync(
            id, projectId, priorityId);

        return Ok(result);
    }

    [HttpPut("{priorityId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid priorityId,
        [FromBody] UpdateTaskPriorityDto dto)
    {
        var result = await priorityService.UpdateAsync(
            id, projectId, priorityId, dto);

        return Ok(result);
    }

    [HttpDelete("{priorityId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid priorityId)
    {
        await priorityService.DeleteAsync(id, projectId, priorityId);
        return NoContent();
    }
}
