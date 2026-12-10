
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/sprints/{sprintId:guid}/tasks")]
public class SprintTasksController(
    ISprintTaskService sprintTaskService) : ControllerBase
{
    [HttpPost("{taskId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Assign(
        Guid id,
        Guid projectId,
        Guid sprintId,
        Guid taskId)
    {
        var result = await sprintTaskService.AssignAsync(
            id, projectId, sprintId, taskId);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetTasks(
        Guid id,
        Guid projectId,
        Guid sprintId)
    {
        var result = await sprintTaskService.GetTasksAsync(
            id, projectId, sprintId);

        return Ok(result);
    }

    [HttpDelete("{taskId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        Guid projectId,
        Guid sprintId,
        Guid taskId)
    {
        await sprintTaskService.RemoveAsync(
            id, projectId, sprintId, taskId);

        return NoContent();
    }
}
