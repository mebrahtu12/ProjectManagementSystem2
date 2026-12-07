
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Teams;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/teams")]
[Authorize]
public class TeamsController(ITeamService teamService)
    : ControllerBase
{
    // POST: api/organizations/{id}/teams
    [HttpPost]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> CreateTeam(
        Guid id,
        [FromBody] CreateTeamDto dto)
    {
        try
        {
            var team = await teamService.CreateAsync(id, dto);

            return StatusCode(
                StatusCodes.Status201Created,
                team);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // GET: api/organizations/{id}/teams
    [HttpGet]
    [Authorize(Policy = PermissionCodes.TeamsRead)]
    public async Task<IActionResult> GetTeams(Guid id)
    {
        try
        {
            var teams = await teamService.GetAllAsync(id);
            return Ok(teams);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // GET: api/organizations/{id}/teams/{teamId}
    [HttpGet("{teamId:guid}")]
    [Authorize(Policy = PermissionCodes.TeamsRead)]
    public async Task<IActionResult> GetTeam(
        Guid id,
        Guid teamId)
    {
        try
        {
            var team = await teamService.GetByIdAsync(id, teamId);
            return Ok(team);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // PUT: api/organizations/{id}/teams/{teamId}
    [HttpPut("{teamId:guid}")]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> UpdateTeam(
        Guid id,
        Guid teamId,
        [FromBody] UpdateTeamDto dto)
    {
        try
        {
            var team = await teamService.UpdateAsync(
                id, teamId, dto);

            return Ok(team);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/organizations/{id}/teams/{teamId}
    [HttpDelete("{teamId:guid}")]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> DeactivateTeam(
        Guid id,
        Guid teamId)
    {
        try
        {
            await teamService.DeactivateAsync(id, teamId);

            return Ok(new
            {
                message = "Team deactivated successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PATCH: api/organizations/{id}/teams/{teamId}/reactivate
    [HttpPatch("{teamId:guid}/reactivate")]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> ReactivateTeam(
        Guid id,
        Guid teamId)
    {
        try
        {
            await teamService.ReactivateAsync(id, teamId);

            return Ok(new
            {
                message = "Team reactivated successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
