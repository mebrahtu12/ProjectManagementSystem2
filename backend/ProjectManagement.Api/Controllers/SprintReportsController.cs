using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/sprints/{sprintId:guid}/reports")]
public class SprintReportsController(
    ISprintReportService reportService) : ControllerBase
{
    [HttpPost("generate")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Generate(
        Guid id,
        Guid projectId,
        Guid sprintId)
    {
        var result = await reportService.GenerateAsync(
            id,
            projectId,
            sprintId);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid sprintId)
    {
        var result = await reportService.GetAllAsync(
            id,
            projectId,
            sprintId);

        return Ok(result);
    }

    [HttpGet("latest")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetLatest(
        Guid id,
        Guid projectId,
        Guid sprintId)
    {
        var result = await reportService.GetLatestAsync(
            id,
            projectId,
            sprintId);

        return Ok(result);
    }
}
