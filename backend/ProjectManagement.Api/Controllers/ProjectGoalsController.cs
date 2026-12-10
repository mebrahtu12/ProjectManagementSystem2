using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectGoals;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/goals")]
[Authorize]
public class ProjectGoalsController(
    IProjectGoalService goalService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateProjectGoalDto dto)
    {
        var result = await goalService.CreateAsync(id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id,
                projectId,
                goalId = result.Id
            },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await goalService.GetAllAsync(id, projectId);

        return Ok(result);
    }

    [HttpGet("{goalId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid goalId)
    {
        var result = await goalService.GetByIdAsync(
            id,
            projectId,
            goalId);

        return Ok(result);
    }

    [HttpPut("{goalId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid goalId,
        [FromBody] UpdateProjectGoalDto dto)
    {
        var result = await goalService.UpdateAsync(
            id,
            projectId,
            goalId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{goalId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid goalId)
    {
        await goalService.DeleteAsync(id, projectId, goalId);

        return NoContent();
    }
}
