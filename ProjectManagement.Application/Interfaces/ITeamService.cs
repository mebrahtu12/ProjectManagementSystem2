
using ProjectManagement.Application.DTOs.Teams;

namespace ProjectManagement.Application.Interfaces;

public interface ITeamService
{
    Task<TeamResponseDto> CreateAsync(
        Guid organizationId,
        CreateTeamDto dto);

    Task<IReadOnlyList<TeamResponseDto>> GetAllAsync(
        Guid organizationId);

    Task<TeamResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid teamId);

    Task<TeamResponseDto> UpdateAsync(
        Guid organizationId,
        Guid teamId,
        UpdateTeamDto dto);

    Task DeactivateAsync(
        Guid organizationId,
        Guid teamId);

    Task ReactivateAsync(
        Guid organizationId,
        Guid teamId);
}

