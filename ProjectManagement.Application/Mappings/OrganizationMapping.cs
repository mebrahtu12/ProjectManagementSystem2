
using ProjectManagement.Application.DTOs.Organizations;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Mappings;

public static class OrganizationMapping
{
    public static OrganizationResponseDto ToResponseDto(
        this Organization organization)
    {
        return new OrganizationResponseDto
        {
            Id = organization.Id,
            Name = organization.Name,
            Slug = organization.Slug,
            Plan = organization.Plan,
            Status = organization.Status,
            CreatedAt = organization.CreatedAt
        };
    }
}

