using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectRetrospectives;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/retrospectives")]
public class ProjectRetrospectivesController(
    IProjectRetrospectiveService retrospectiveService)
    : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateProjectRetrospectiveDto dto)
    {
        var result = await retrospectiveService.CreateAsync(
            id,
            projectId,
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id,
                projectId,
                retrospectiveId = result.Id
            },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await retrospectiveService.GetAllAsync(
            id,
            projectId);

        return Ok(result);
    }

    [HttpGet("{retrospectiveId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid retrospectiveId)
    {
        var result = await retrospectiveService.GetByIdAsync(
            id,
            projectId,
            retrospectiveId);

        return Ok(result);
    }

    [HttpPut("{retrospectiveId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid retrospectiveId,
        [FromBody] UpdateProjectRetrospectiveDto dto)
    {
        var result = await retrospectiveService.UpdateAsync(
            id,
            projectId,
            retrospectiveId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{retrospectiveId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid retrospectiveId)
    {
        await retrospectiveService.DeleteAsync(
            id,
            projectId,
            retrospectiveId);

        return NoContent();
    }
}
