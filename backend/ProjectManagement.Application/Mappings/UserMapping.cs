
using ProjectManagement.Application.DTOs.Users;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Mappings;

public static class UserMapping
{
    public static UserResponseDto ToResponseDto(this User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            AvatarUrl = user.AvatarUrl,
            Timezone = user.Timezone,
            Status = user.Status,
            CreatedAt = user.CreatedAt
        };
    }
}
