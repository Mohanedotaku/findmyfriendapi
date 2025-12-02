using findmyfriendapi.Models;
using findmyfriendapi.Models.DTOs;

namespace findmyfriendapi.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    string GenerateJwtToken(User user);
    bool VerifyPassword(string password, string passwordHash);
    string HashPassword(string password);
}
