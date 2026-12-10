using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.BoardTasks;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/boards/{boardId:guid}/tasks")]
public class BoardTasksController(
    IBoardTaskService boardTaskService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid boardId)
    {
        var result = await boardTaskService.GetAllAsync(
            id, projectId, boardId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Add(
        Guid id,
        Guid projectId,
        Guid boardId,
        [FromBody] AddBoardTaskDto dto)
    {
        var result = await boardTaskService.AddAsync(
            id, projectId, boardId, dto);

        return Ok(result);
    }

    [HttpPut("{taskId:guid}/move")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Move(
        Guid id,
        Guid projectId,
        Guid boardId,
        Guid taskId,
        [FromBody] MoveBoardTaskDto dto)
    {
        var result = await boardTaskService.MoveAsync(
            id, projectId, boardId, taskId, dto);

        return Ok(result);
    }

    [HttpDelete("{taskId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        Guid projectId,
        Guid boardId,
        Guid taskId)
    {
        await boardTaskService.RemoveAsync(
            id, projectId, boardId, taskId);

        return NoContent();
    }
}
