
using ProjectManagement.Application.DTOs.Teams;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TeamService(
    ITeamRepository teamRepository,
    IOrganizationRepository organizationRepository,
    IUnitOfWork unitOfWork)
    : ITeamService
{
    public async Task<TeamResponseDto> CreateAsync(
        Guid organizationId,
        CreateTeamDto dto)
    {
        var organization = await organizationRepository
            .GetByIdAsync(organizationId);

        if (organization == null)
            throw new KeyNotFoundException("Organization not found.");

        var name = dto.Name.Trim();

        if (await teamRepository.ExistsByNameAsync(
            organizationId, name))
        {
            throw new InvalidOperationException(
                "A team with this name already exists in this organization.");
        }

        var team = new Team
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            Name = name,
            Description = dto.Description.Trim(),
            Status = "Active",
            CreatedAt = DateTimeOffset.UtcNow
        };

        await teamRepository.AddAsync(team);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(team);
    }

    public async Task<IReadOnlyList<TeamResponseDto>> GetAllAsync(
        Guid organizationId)
    {
        var organization = await organizationRepository
            .GetByIdAsync(organizationId);

        if (organization == null)
            throw new KeyNotFoundException("Organization not found.");

        var teams = await teamRepository
            .GetByOrganizationIdAsync(organizationId);

        return teams.Select(MapToResponse).ToList();
    }

    public async Task<TeamResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid teamId)
    {
        var team = await teamRepository
            .GetByIdAndOrganizationAsync(organizationId, teamId);

        if (team == null)
            throw new KeyNotFoundException("Team not found.");

        return MapToResponse(team);
    }

    public async Task<TeamResponseDto> UpdateAsync(
        Guid organizationId,
        Guid teamId,
        UpdateTeamDto dto)
    {
        var team = await teamRepository
            .GetByIdAndOrganizationAsync(organizationId, teamId);

        if (team == null)
            throw new KeyNotFoundException("Team not found.");

        if (team.Status == "Inactive")
            throw new InvalidOperationException(
                "An inactive team cannot be updated. Reactivate it first.");

        var name = dto.Name.Trim();

        if (await teamRepository.ExistsByNameAsync(
            organizationId, name, teamId))
        {
            throw new InvalidOperationException(
                "Another team with this name already exists.");
        }

        team.Name = name;
        team.Description = dto.Description.Trim();

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(team);
    }

    public async Task DeactivateAsync(
        Guid organizationId,
        Guid teamId)
    {
        var team = await teamRepository
            .GetByIdAndOrganizationAsync(organizationId, teamId);

        if (team == null)
            throw new KeyNotFoundException("Team not found.");

        if (team.Status == "Inactive")
            throw new InvalidOperationException(
                "This team is already inactive.");

        team.Status = "Inactive";

        await unitOfWork.SaveChangesAsync();
    }

    public async Task ReactivateAsync(
        Guid organizationId,
        Guid teamId)
    {
        var team = await teamRepository
            .GetByIdAndOrganizationAsync(organizationId, teamId);

        if (team == null)
            throw new KeyNotFoundException("Team not found.");

        if (team.Status == "Active")
            throw new InvalidOperationException(
                "This team is already active.");

        if (await teamRepository.ExistsByNameAsync(
            organizationId, team.Name, teamId))
        {
            throw new InvalidOperationException(
                "Another team with this name already exists.");
        }

        team.Status = "Active";

        await unitOfWork.SaveChangesAsync();
    }

    private static TeamResponseDto MapToResponse(Team team)
    {
        return new TeamResponseDto
        {
            Id = team.Id,
            OrganizationId = team.OrganizationId,
            ProjectId = team.ProjectId,
            Name = team.Name,
            Description = team.Description,
            Status = team.Status,
            CreatedAt = team.CreatedAt
        };
    }
}
