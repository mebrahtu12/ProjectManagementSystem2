
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectPhases;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{organizationId:guid}/projects/{projectId:guid}/phases")]
[Authorize]
public class ProjectPhasesController : ControllerBase
{
    private readonly IProjectPhaseService _phaseService;

    public ProjectPhasesController(IProjectPhaseService phaseService)
    {
        _phaseService = phaseService;
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid organizationId,
        Guid projectId,
        [FromBody] CreateProjectPhaseDto dto)
    {
        var result = await _phaseService.CreateAsync(
            organizationId, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { organizationId, projectId, phaseId = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid organizationId,
        Guid projectId)
    {
        var result = await _phaseService.GetAllAsync(
            organizationId, projectId);

        return Ok(result);
    }

    [HttpGet("{phaseId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid organizationId,
        Guid projectId,
        Guid phaseId)
    {
        var result = await _phaseService.GetByIdAsync(
            organizationId, projectId, phaseId);

        return Ok(result);
    }

    [HttpPut("{phaseId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid organizationId,
        Guid projectId,
        Guid phaseId,
        [FromBody] UpdateProjectPhaseDto dto)
    {
        var result = await _phaseService.UpdateAsync(
            organizationId, projectId, phaseId, dto);

        return Ok(result);
    }

    [HttpDelete("{phaseId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid organizationId,
        Guid projectId,
        Guid phaseId)
    {
        await _phaseService.DeleteAsync(
            organizationId, projectId, phaseId);

        return NoContent();
    }
}
