using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.GoalTaskLinks;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/goals/{goalId:guid}/tasks")]
public class GoalTaskLinksController(
    IGoalTaskLinkService linkService)
    : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        Guid goalId,
        [FromBody] CreateGoalTaskLinkDto dto)
    {
        dto.GoalId = goalId;

        var result = await linkService.CreateAsync(
            id,
            projectId,
            dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetByGoal(
        Guid id,
        Guid projectId,
        Guid goalId)
    {
        var result = await linkService.GetByGoalAsync(
            id,
            projectId,
            goalId);

        return Ok(result);
    }

    [HttpPut("{linkId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid goalId,
        Guid linkId,
        [FromBody] UpdateGoalTaskLinkDto dto)
    {
        var result = await linkService.UpdateAsync(
            id,
            projectId,
            goalId,
            linkId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{linkId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid goalId,
        Guid linkId)
    {
        await linkService.DeleteAsync(
            id,
            projectId,
            goalId,
            linkId);

        return NoContent();
    }
}
