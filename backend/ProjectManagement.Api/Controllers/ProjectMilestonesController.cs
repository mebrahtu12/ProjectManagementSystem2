
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectMilestones;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/milestones")]
public class ProjectMilestonesController(
    IProjectMilestoneService milestoneService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateProjectMilestoneDto dto)
    {
        var result = await milestoneService.CreateAsync(
            id, projectId, dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await milestoneService.GetAllAsync(
            id, projectId);

        return Ok(result);
    }

    [HttpGet("{milestoneId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid milestoneId)
    {
        var result = await milestoneService.GetByIdAsync(
            id, projectId, milestoneId);

        return Ok(result);
    }

    [HttpPut("{milestoneId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid milestoneId,
        [FromBody] UpdateProjectMilestoneDto dto)
    {
        var result = await milestoneService.UpdateAsync(
            id, projectId, milestoneId, dto);

        return Ok(result);
    }

    [HttpDelete("{milestoneId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid milestoneId)
    {
        await milestoneService.DeleteAsync(
            id, projectId, milestoneId);

        return NoContent();
    }
}
