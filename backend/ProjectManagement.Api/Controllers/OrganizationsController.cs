
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.DTOs.Organizations;
using ProjectManagement.Application.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ProjectManagement.Application.Constants;
namespace ProjectManagement.Api.Controllers;
using ProjectManagement.Application.DTOs.OrganizationMembers;
[Authorize]
[ApiController]
[Route("api/organizations")]
public class OrganizationsController(
    IOrganizationService organizationService,
    IOrganizationMemberService organizationMemberService) : ControllerBase
{
    [Authorize(Policy = PermissionCodes.OrganizationRead)]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var organization =
            await organizationService.GetByIdAsync(id);

        if (organization is null)
            return NotFound(new { message = "Organization not found." });

        return Ok(organization);
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var organization =
            await organizationService.GetBySlugAsync(slug);

        if (organization is null)
            return NotFound(new { message = "Organization not found." });

        return Ok(organization);
    }

    [HttpGet("{id:guid}/members")]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetMembers(Guid id)
    {
        // Get the current user's ID from the JWT.
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        // Retrieve members only if the current user belongs
        // to this organization.
        var members = await organizationMemberService.GetMembersAsync(
            id,
            userId);

        if (members is null)
        {
            return Forbid();
        }

        return Ok(members);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateOrganizationDto dto)
    {
        var userIdValue = User.FindFirstValue(
           ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var creatorUserId))
        {
            return Unauthorized();
        }
        var existing =
            await organizationService.GetBySlugAsync(dto.Slug);

        if (existing is not null)
            return Conflict(new { message = "This organization slug already exists." });

        var organization =
            await organizationService.CreateAsync(dto, creatorUserId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = organization.Id },
            organization);
    }


    [HttpPost("{id:guid}/members")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> AddMember(
        Guid id,
        [FromBody] AddOrganizationMemberDto dto)
    {
        try
        {
            var requestingUserId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var member = await organizationMemberService.AddMemberAsync(
                id,
                requestingUserId,
                dto);

            return StatusCode(
                StatusCodes.Status201Created,
                member);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }


    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionCodes.OrganizationUpdate)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateOrganizationDto dto)
    {
        var existingSlug =
            await organizationService.GetBySlugAsync(dto.Slug);

        if (existingSlug is not null && existingSlug.Id != id)
            return Conflict(new { message = "This organization slug is already in use." });

        var organization =
            await organizationService.UpdateAsync(id, dto);

        if (organization is null)
            return NotFound(new { message = "Organization not found." });

        return Ok(organization);
    }


    [HttpPut("{id:guid}/members/{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> UpdateMember(
        Guid id,
        Guid memberId,
        [FromBody] UpdateOrganizationMemberDto dto)
    {
        try
        {
            var requestingUserId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var member = await organizationMemberService.UpdateMemberAsync(
                id,
                memberId,
                requestingUserId,
                dto);

            return Ok(member);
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

    [HttpDelete("{id:guid}/members/{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> RemoveMember(
    Guid id,
    Guid memberId)
    {
        try
        {
            await organizationMemberService.RemoveMemberAsync(
                id,
                memberId);

            return Ok(new
            {
                message = "Member removed successfully."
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

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionCodes.OrganizationDelete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await organizationService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Organization not found." });

        return NoContent();
    }
}
