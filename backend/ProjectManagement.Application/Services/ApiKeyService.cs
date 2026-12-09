using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ProjectManagement.Application.DTOs.ApiKeys;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ApiKeyService(
    IApiKeyRepository apiKeyRepository,
    IOrganizationRepository organizationRepository,
    IOrganizationMemberRepository memberRepository,
    IUnitOfWork unitOfWork)
    : IApiKeyService
{
    public async Task<CreatedApiKeyResponseDto> CreateAsync(
        Guid organizationId,
        Guid userId,
        CreateApiKeyDto dto)
    {
        var organization = await organizationRepository.GetByIdAsync(
            organizationId);

        if (organization is null)
        {
            throw new KeyNotFoundException("Organization not found.");
        }

        var member = await memberRepository.GetByOrganizationAndUserAsync(
            organizationId,
            userId);

        if (member is null)
        {
            throw new UnauthorizedAccessException(
                "You are not an active member of this organization.");
        }

        if (dto.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new ArgumentException(
                "API key expiration must be in the future.");
        }

        var name = dto.Name.Trim();

        var exists = await apiKeyRepository.ExistsByNameAsync(
            organizationId,
            name);

        if (exists)
        {
            throw new InvalidOperationException(
                "An API key with this name already exists.");
        }

        if (dto.Scopes is null ||
            dto.Scopes.Count == 0 ||
            dto.Scopes.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "At least one valid API key scope is required.");
        }

        var scopes = dto.Scopes
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Generate a cryptographically secure API key.
        var randomBytes = RandomNumberGenerator.GetBytes(32);

        var base64Key = Convert.ToBase64String(randomBytes);

        var encodedKey = base64Key
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        var rawApiKey = "pm_" + encodedKey;

        // Store only the SHA-256 hash.
        var keyHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(rawApiKey)));

        var apiKey = new ApiKey
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            Name = name,
            KeyHash = keyHash,
            Scopes = JsonSerializer.Serialize(scopes),
            ExpiresAt = dto.ExpiresAt,
            LastUsedAt = DateTimeOffset.MinValue,
            CreatedById = userId
        };

        await apiKeyRepository.AddAsync(apiKey);
        await unitOfWork.SaveChangesAsync();

        return new CreatedApiKeyResponseDto
        {
            Id = apiKey.Id,
            Name = apiKey.Name,
            ApiKey = rawApiKey,
            ExpiresAt = apiKey.ExpiresAt,
            Scopes = scopes
        };
    }

    public async Task<IReadOnlyList<ApiKeyResponseDto>> GetAllAsync(
        Guid organizationId)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var keys = await apiKeyRepository.GetByOrganizationIdAsync(
            organizationId);

        return keys.Select(MapToResponse).ToList();
    }

    public async Task<ApiKeyResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid apiKeyId)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var apiKey = await GetApiKeyAsync(
            organizationId,
            apiKeyId);

        return MapToResponse(apiKey);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid apiKeyId)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var apiKey = await GetApiKeyAsync(
            organizationId,
            apiKeyId);

        // Deleting the record revokes the key.
        await apiKeyRepository.RemoveAsync(apiKey);

        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureOrganizationExistsAsync(
        Guid organizationId)
    {
        var organization = await organizationRepository.GetByIdAsync(
            organizationId);

        if (organization is null)
        {
            throw new KeyNotFoundException("Organization not found.");
        }
    }

    private async Task<ApiKey> GetApiKeyAsync(
        Guid organizationId,
        Guid apiKeyId)
    {
        var apiKey =
            await apiKeyRepository.GetByIdAndOrganizationAsync(
                organizationId,
                apiKeyId);

        if (apiKey is null)
        {
            throw new KeyNotFoundException("API key not found.");
        }

        return apiKey;
    }

    private static ApiKeyResponseDto MapToResponse(ApiKey apiKey)
    {
        List<string> scopes;

        try
        {
            scopes = JsonSerializer.Deserialize<List<string>>(
                apiKey.Scopes) ?? new List<string>();
        }
        catch (JsonException)
        {
            scopes = new List<string>();
        }

        return new ApiKeyResponseDto
        {
            Id = apiKey.Id,
            OrganizationId = apiKey.OrganizationId,
            Name = apiKey.Name,
            Scopes = scopes,
            ExpiresAt = apiKey.ExpiresAt,

            // MinValue means the key has never been used.
            LastUsedAt = apiKey.LastUsedAt == DateTimeOffset.MinValue
                ? null
                : apiKey.LastUsedAt,

            CreatedById = apiKey.CreatedById
        };
    }
}
