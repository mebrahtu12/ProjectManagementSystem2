
using ProjectManagement.Application.DTOs.Users;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Mappings;

namespace ProjectManagement.Application.Services;

public class UserService(IUserRepository userRepository)
    : IUserService
{
    public async Task<UserResponseDto?> GetByIdAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id);

        return user?.ToResponseDto();
    }

    public async Task<UserResponseDto?> GetByEmailAsync(string email)
    {
        var user = await userRepository.GetByEmailAsync(email);

        return user?.ToResponseDto();
    }
}

