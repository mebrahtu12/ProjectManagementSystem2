using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.TaskAssignees;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/tasks/{taskId:guid}/assignees")]
[Authorize]
public class TaskAssigneesController(
    ITaskAssigneeService assigneeService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid taskId)
    {
        var result = await assigneeService.GetAllAsync(
            id,
            projectId,
            taskId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Add(
        Guid id,
        Guid projectId,
        Guid taskId,
        [FromBody] CreateTaskAssigneeDto dto)
    {
        var result = await assigneeService.AddAsync(
            id,
            projectId,
            taskId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{assigneeId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        Guid projectId,
        Guid taskId,
        Guid assigneeId)
    {
        await assigneeService.RemoveAsync(
            id,
            projectId,
            taskId,
            assigneeId);

        return NoContent();
    }
}
