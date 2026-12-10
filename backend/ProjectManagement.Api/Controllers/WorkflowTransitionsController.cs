
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.WorkflowTransitions;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/workflow-transitions")]
[Authorize]
public class WorkflowTransitionsController(
    IWorkflowTransitionService transitionService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateWorkflowTransitionDto dto)
    {
        var result = await transitionService.CreateAsync(
            id,
            projectId,
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id,
                projectId,
                transitionId = result.Id
            },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await transitionService.GetAllAsync(
            id,
            projectId);

        return Ok(result);
    }

    [HttpGet("{transitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid transitionId)
    {
        var result = await transitionService.GetByIdAsync(
            id,
            projectId,
            transitionId);

        return Ok(result);
    }

    [HttpPut("{transitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid transitionId,
        [FromBody] UpdateWorkflowTransitionDto dto)
    {
        var result = await transitionService.UpdateAsync(
            id,
            projectId,
            transitionId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{transitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid transitionId)
    {
        await transitionService.DeleteAsync(
            id,
            projectId,
            transitionId);

        return NoContent();
    }
}
