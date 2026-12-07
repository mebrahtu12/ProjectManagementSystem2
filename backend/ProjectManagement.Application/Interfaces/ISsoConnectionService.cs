using ProjectManagement.Application.DTOs.SsoConnections;

namespace ProjectManagement.Application.Interfaces.Services;

public interface ISsoConnectionService
{
    Task<SsoConnectionResponseDto> CreateAsync(
        Guid organizationId,
        CreateSsoConnectionDto dto);

    Task<IReadOnlyList<SsoConnectionResponseDto>> GetAllAsync(
        Guid organizationId);

    Task<SsoConnectionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid connectionId);

    Task<SsoConnectionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid connectionId,
        UpdateSsoConnectionDto dto);

    Task<SsoConnectionResponseDto> UpdateStatusAsync(
        Guid organizationId,
        Guid connectionId,
        bool isActive);
}
