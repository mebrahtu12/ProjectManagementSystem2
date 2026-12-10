
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/tasks/{taskId:guid}/labels")]
[Authorize]
public class TaskLabelsController(
    ITaskLabelService taskLabelService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetByTask(
        Guid id,
        Guid projectId,
        Guid taskId)
    {
        var result = await taskLabelService.GetByTaskAsync(
            id, projectId, taskId);

        return Ok(result);
    }

    [HttpPost("{labelId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Assign(
        Guid id,
        Guid projectId,
        Guid taskId,
        Guid labelId)
    {
        var result = await taskLabelService.AssignAsync(
            id, projectId, taskId, labelId);

        return Ok(result);
    }

    [HttpDelete("{labelId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        Guid projectId,
        Guid taskId,
        Guid labelId)
    {
        await taskLabelService.RemoveAsync(
            id, projectId, taskId, labelId);

        return NoContent();
    }
}
