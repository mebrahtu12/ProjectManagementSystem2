
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.TaskDependencies;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/task-dependencies")]
[Authorize]
public class TaskDependenciesController(
    ITaskDependencyService dependencyService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateTaskDependencyDto dto)
    {
        var result = await dependencyService.CreateAsync(
            id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id, projectId, dependencyId = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await dependencyService.GetAllAsync(
            id, projectId);

        return Ok(result);
    }

    [HttpGet("{dependencyId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid dependencyId)
    {
        var result = await dependencyService.GetByIdAsync(
            id, projectId, dependencyId);

        return Ok(result);
    }

    [HttpPut("{dependencyId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid dependencyId,
        [FromBody] UpdateTaskDependencyDto dto)
    {
        var result = await dependencyService.UpdateAsync(
            id, projectId, dependencyId, dto);

        return Ok(result);
    }

    [HttpDelete("{dependencyId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid dependencyId)
    {
        await dependencyService.DeleteAsync(
            id, projectId, dependencyId);

        return NoContent();
    }
}
