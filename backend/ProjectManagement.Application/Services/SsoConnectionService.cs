using System.Text.Json;
using ProjectManagement.Application.DTOs.SsoConnections;
using ProjectManagement.Application.Interfaces.Repositories;
using ProjectManagement.Application.Interfaces.Services;
using ProjectManagement.Application.Interfaces;

using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class SsoConnectionService : ISsoConnectionService
{
    private readonly ISsoConnectionRepository _ssoRepository;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SsoConnectionService(
        ISsoConnectionRepository ssoRepository,
        IOrganizationRepository organizationRepository,
        IUnitOfWork unitOfWork)
    {
        _ssoRepository = ssoRepository;
        _organizationRepository = organizationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<SsoConnectionResponseDto> CreateAsync(
        Guid organizationId,
        CreateSsoConnectionDto dto)
    {
        var organization =
            await _organizationRepository.GetByIdAsync(organizationId);

        if (organization is null)
            throw new KeyNotFoundException("Organization not found.");

        ValidateConfig(dto.Config);

        var domain = NormalizeDomain(dto.Domain);

        var exists = await _ssoRepository.ExistsForDomainAsync(
            organizationId,
            domain);

        if (exists)
            throw new InvalidOperationException(
                "An SSO connection already exists for this domain.");

        var connection = new SsoConnection
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            Protocol = dto.Protocol.ToUpperInvariant(),
            Domain = domain,
            Config = dto.Config,
            IsActive = true
        };

        await _ssoRepository.AddAsync(connection);
        await _unitOfWork.SaveChangesAsync();

        return Map(connection);
    }

    public async Task<IReadOnlyList<SsoConnectionResponseDto>>
        GetAllAsync(Guid organizationId)
    {
        var organization =
            await _organizationRepository.GetByIdAsync(organizationId);

        if (organization is null)
            throw new KeyNotFoundException("Organization not found.");

        var connections =
            await _ssoRepository.GetByOrganizationIdAsync(organizationId);

        return connections.Select(Map).ToList();
    }

    public async Task<SsoConnectionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid connectionId)
    {
        var connection =
            await _ssoRepository.GetByIdAndOrganizationAsync(
                organizationId,
                connectionId);

        if (connection is null)
            throw new KeyNotFoundException("SSO connection not found.");

        return Map(connection);
    }

    public async Task<SsoConnectionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid connectionId,
        UpdateSsoConnectionDto dto)
    {
        var connection =
            await _ssoRepository.GetByIdAndOrganizationAsync(
                organizationId,
                connectionId);

        if (connection is null)
            throw new KeyNotFoundException("SSO connection not found.");

        ValidateConfig(dto.Config);

        var domain = NormalizeDomain(dto.Domain);

        var exists = await _ssoRepository.ExistsForDomainAsync(
            organizationId,
            domain,
            connectionId);

        if (exists)
            throw new InvalidOperationException(
                "Another SSO connection already uses this domain.");

        connection.Protocol = dto.Protocol.ToUpperInvariant();
        connection.Domain = domain;
        connection.Config = dto.Config;

        await _unitOfWork.SaveChangesAsync();

        return Map(connection);
    }

    public async Task<SsoConnectionResponseDto> UpdateStatusAsync(
        Guid organizationId,
        Guid connectionId,
        bool isActive)
    {
        var connection =
            await _ssoRepository.GetByIdAndOrganizationAsync(
                organizationId,
                connectionId);

        if (connection is null)
            throw new KeyNotFoundException("SSO connection not found.");

        connection.IsActive = isActive;

        await _unitOfWork.SaveChangesAsync();

        return Map(connection);
    }

    private static string NormalizeDomain(string domain)
    {
        var normalized = domain.Trim().ToLowerInvariant();

        if (normalized.Contains("://") ||
            normalized.Contains('/') ||
            normalized.Contains(' '))
        {
            throw new ArgumentException(
                "Enter a domain name without a protocol or URL path.");
        }

        return normalized;
    }

    private static void ValidateConfig(string config)
    {
        try
        {
            using var document = JsonDocument.Parse(config);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException(
                    "SSO configuration must be a JSON object.");
            }
        }
        catch (JsonException)
        {
            throw new ArgumentException(
                "SSO configuration must contain valid JSON.");
        }
    }

    private static SsoConnectionResponseDto Map(
        SsoConnection connection)
    {
        return new SsoConnectionResponseDto
        {
            Id = connection.Id,
            OrganizationId = connection.OrganizationId,
            Protocol = connection.Protocol,
            Domain = connection.Domain,
            IsActive = connection.IsActive
        };
    }
}
