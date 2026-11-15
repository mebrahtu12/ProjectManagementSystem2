
using ProjectManagement.Application.DTOs.Users;

namespace ProjectManagement.Application.DTOs.Authentication;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public UserResponseDto User { get; set; } = null!;
}

