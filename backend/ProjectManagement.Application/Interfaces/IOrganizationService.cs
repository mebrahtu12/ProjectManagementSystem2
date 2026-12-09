
using ProjectManagement.Application.DTOs.Organizations;

namespace ProjectManagement.Application.Interfaces;

public interface IOrganizationService
{
    Task<OrganizationResponseDto?> GetByIdAsync(Guid id);
    Task<OrganizationResponseDto?> GetBySlugAsync(string slug);
    Task<OrganizationResponseDto> CreateAsync(
     CreateOrganizationDto dto,
     Guid creatorUserId);
    Task<OrganizationResponseDto?> UpdateAsync(Guid id, UpdateOrganizationDto dto);
    Task<bool> DeleteAsync(Guid id);
}
