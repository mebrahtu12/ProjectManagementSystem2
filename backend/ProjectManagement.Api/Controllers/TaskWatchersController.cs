using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.TaskWatchers;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/tasks/{taskId:guid}/watchers")]
public class TaskWatchersController(
    ITaskWatcherService watcherService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid taskId)
    {
        var result = await watcherService.GetAllAsync(
            id, projectId, taskId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Add(
        Guid id,
        Guid projectId,
        Guid taskId,
        [FromBody] CreateTaskWatcherDto dto)
    {
        var result = await watcherService.AddAsync(
            id, projectId, taskId, dto);

        return Ok(result);
    }

    [HttpDelete("{userId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        Guid projectId,
        Guid taskId,
        Guid userId)
    {
        await watcherService.RemoveAsync(
            id, projectId, taskId, userId);

        return NoContent();
    }
}
