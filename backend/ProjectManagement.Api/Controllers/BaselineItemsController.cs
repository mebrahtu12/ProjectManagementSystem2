using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/baselines/{baselineId:guid}/items")]
public class BaselineItemsController(
    IProjectBaselineService baselineService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetItems(
        Guid id,
        Guid projectId,
        Guid baselineId)
    {
        var result = await baselineService.GetItemsAsync(
            id,
            projectId,
            baselineId);

        return Ok(result);
    }
}
