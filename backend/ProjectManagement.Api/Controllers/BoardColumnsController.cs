using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.BoardColumns;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/boards/{boardId:guid}/columns")]
public class BoardColumnsController(
    IBoardColumnService columnService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid boardId)
    {
        var result = await columnService.GetAllAsync(
            id, projectId, boardId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        Guid boardId,
        [FromBody] CreateBoardColumnDto dto)
    {
        var result = await columnService.CreateAsync(
            id, projectId, boardId, dto);

        return Ok(result);
    }

    [HttpPut("{columnId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid boardId,
        Guid columnId,
        [FromBody] UpdateBoardColumnDto dto)
    {
        var result = await columnService.UpdateAsync(
            id, projectId, boardId, columnId, dto);

        return Ok(result);
    }

    [HttpDelete("{columnId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid boardId,
        Guid columnId)
    {
        await columnService.DeleteAsync(
            id, projectId, boardId, columnId);

        return NoContent();
    }
}
