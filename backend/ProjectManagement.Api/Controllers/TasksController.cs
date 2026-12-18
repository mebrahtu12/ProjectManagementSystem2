
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/tasks")]
[Authorize]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateTaskDto dto)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var reporterId))
        {
            return Unauthorized("Invalid authenticated user.");
        }

        var result = await taskService.CreateAsync(
            id,
            projectId,
            reporterId,
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id,
                projectId,
                taskId = result.Id
            },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await taskService.GetAllAsync(
            id,
            projectId);

        return Ok(result);
    }

    [HttpGet("{taskId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid taskId)
    {
        var result = await taskService.GetByIdAsync(
            id,
            projectId,
            taskId);

        return Ok(result);
    }

    [HttpPut("{taskId:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid taskId,
        [FromBody] UpdateTaskDto dto)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var requesterId))
        {
            return Unauthorized("Invalid authenticated user.");
        }

        var result = await taskService.UpdateAsync(
            id,
            projectId,
            taskId,
            requesterId,
            dto);

        return Ok(result);
    }


[HttpPatch("{taskId:guid}/progress")]
public async Task<IActionResult> UpdateProgress(
    Guid id,
    Guid projectId,
    Guid taskId,
    [FromBody] UpdateTaskProgressDto dto)
{
    var userIdValue = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (!Guid.TryParse(userIdValue, out var requesterId))
    {
        return Unauthorized("Invalid authenticated user.");
    }

    var result = await taskService.UpdateProgressAsync(
        id,
        projectId,
        taskId,
        requesterId,
        dto);

    return Ok(result);
}


    [HttpDelete("{taskId:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid taskId)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var requesterId))
        {
            return Unauthorized("Invalid authenticated user.");
        }

        await taskService.DeleteAsync(
            id,
            projectId,
            taskId,
            requesterId);

        return NoContent();
    }
}
