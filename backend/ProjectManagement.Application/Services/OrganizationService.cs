
using ProjectManagement.Application.DTOs.Organizations;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Mappings;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class OrganizationService(
    IOrganizationRepository organizationRepository,
    IRoleService roleService,
    IUnitOfWork unitOfWork) : IOrganizationService
{
    public async Task<OrganizationResponseDto?> GetByIdAsync(Guid id)
    {
        var organization =
            await organizationRepository.GetByIdAsync(id);

        return organization?.ToResponseDto();
    }

    public async Task<OrganizationResponseDto?> GetBySlugAsync(string slug)
    {
        var organization =
            await organizationRepository.GetBySlugAsync(slug);

        return organization?.ToResponseDto();
    }

    public async Task<OrganizationResponseDto> CreateAsync(
        CreateOrganizationDto dto,
        Guid creatorUserId)
    {
        // 1. Create the organization.
        var organization = new Organization
        {
            Name = dto.Name,
            Slug = dto.Slug,
            Plan = dto.Plan,
            Status = dto.Status
        };

        // 2. Add the creator as the first active member.
        var ownerMembership = new OrganizationMember
        {
            UserId = creatorUserId,
            Status = "Active"
        };

        organization.Members.Add(ownerMembership);

        // 3. Save the organization and membership first.
        await organizationRepository.AddAsync(organization);
        await unitOfWork.SaveChangesAsync();

        // 4. Create default roles and assign Owner.
        await roleService.InitializeOrganizationRolesAsync(
            organization.Id,
            ownerMembership.Id);

        // 5. Return the organization response.
        return organization.ToResponseDto();
    }
    public async Task<OrganizationResponseDto?> UpdateAsync(
        Guid id,
        UpdateOrganizationDto dto)
    {
        var organization =
            await organizationRepository.GetByIdAsync(id);

        if (organization is null)
            return null;

        organization.Name = dto.Name;
        organization.Slug = dto.Slug;
        organization.Plan = dto.Plan;
        // Status is intentionally not changed here: deactivating or
        // reactivating goes through Settings Danger zone (Owner only,
        // organization-name + password confirmation). dto.Status is ignored.

        await organizationRepository.UpdateAsync(organization);
        await unitOfWork.SaveChangesAsync();

        return organization.ToResponseDto();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var organization =
            await organizationRepository.GetByIdAsync(id);

        if (organization is null)
            return false;

        await organizationRepository.DeleteAsync(organization);
        await unitOfWork.SaveChangesAsync();

        return true;
    }
}
