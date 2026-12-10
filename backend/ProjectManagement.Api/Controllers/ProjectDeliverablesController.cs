
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectDeliverables;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/milestones/{milestoneId:guid}/deliverables")]
public class ProjectDeliverablesController(
    IProjectDeliverableService deliverableService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        Guid milestoneId,
        [FromBody] CreateProjectDeliverableDto dto)
    {
        var result = await deliverableService.CreateAsync(
            id, projectId, milestoneId, dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid milestoneId)
    {
        var result = await deliverableService.GetAllAsync(
            id, projectId, milestoneId);

        return Ok(result);
    }

    [HttpGet("{deliverableId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId)
    {
        var result = await deliverableService.GetByIdAsync(
            id, projectId, milestoneId, deliverableId);

        return Ok(result);
    }

    [HttpPut("{deliverableId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId,
        [FromBody] UpdateProjectDeliverableDto dto)
    {
        var result = await deliverableService.UpdateAsync(
            id, projectId, milestoneId, deliverableId, dto);

        return Ok(result);
    }

    [HttpDelete("{deliverableId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId)
    {
        await deliverableService.DeleteAsync(
            id, projectId, milestoneId, deliverableId);

        return NoContent();
    }
}
