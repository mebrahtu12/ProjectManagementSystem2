using ProjectManagement.Application.DTOs.ApiKeys;

namespace ProjectManagement.Application.Interfaces;

public interface IApiKeyService
{
    Task<CreatedApiKeyResponseDto> CreateAsync(
        Guid organizationId,
        Guid userId,
        CreateApiKeyDto dto);

    Task<IReadOnlyList<ApiKeyResponseDto>> GetAllAsync(
        Guid organizationId);

    Task<ApiKeyResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid apiKeyId);

    Task DeleteAsync(
        Guid organizationId,
        Guid apiKeyId);
}
