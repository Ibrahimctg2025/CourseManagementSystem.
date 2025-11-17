
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CourseManagementSystem.Core.Entities;
using CourseManagementSystem.Core.DTOs.Auth;

namespace CourseManagementSystem.Infrastructure.Services;

public interface IJwtService
{
    string GenerateToken(User user);
    TokenResponseDto CreateTokenResponse(User user, string token);
}

