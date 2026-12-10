using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Boards;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/boards")]
public class BoardsController(
    IBoardService boardService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await boardService.GetAllAsync(id, projectId);

        return Ok(result);
    }

    [HttpGet("{boardId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid boardId)
    {
        var result = await boardService.GetByIdAsync(
            id, projectId, boardId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateBoardDto dto)
    {
        var result = await boardService.CreateAsync(
            id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id, projectId, boardId = result.Id },
            result);
    }

    [HttpPut("{boardId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid boardId,
        [FromBody] UpdateBoardDto dto)
    {
        var result = await boardService.UpdateAsync(
            id, projectId, boardId, dto);

        return Ok(result);
    }

    [HttpDelete("{boardId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid boardId)
    {
        await boardService.DeleteAsync(id, projectId, boardId);

        return NoContent();
    }
}
