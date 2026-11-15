
using ProjectManagement.Application.DTOs.Users;

namespace ProjectManagement.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto?> GetByIdAsync(Guid id);
    Task<UserResponseDto?> GetByEmailAsync(string email);
}

