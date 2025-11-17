

using CourseManagementSystem.Core.DTOs.Auth;
using CourseManagementSystem.Core.Entities;
using CourseManagementSystem.Core.Interfaces;

namespace CourseManagementSystem.Infrastructure.Services;

public interface IAuthService
{
    Task<TokenResponseDto> LoginAsync(LoginDto loginDto);
    Task<TokenResponseDto> RegisterAsync(RegisterDto registerDto);
}
