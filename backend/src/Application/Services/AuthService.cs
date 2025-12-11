using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Application.DTOs.UserAccountDtos;
using Domain.Entities;
using Domain.Enums;
using Application.Interfaces.IServices;

namespace Application.Services;

/// <summary>
/// Provides shared authentication logic for handlers (JWT generation, user mapping, etc).
/// </summary>
public class AuthService(IConfiguration configuration): IAuthService
{
    /// <summary>
    /// Application configuration for JWT and other settings.
    /// </summary>
    private readonly IConfiguration _configuration = configuration;

    /// <summary>
    /// Generates a JWT token for the specified user and roles.
    /// </summary>
    /// <param name="user">Identity user.</param>
    /// <param name="roles">List of user roles.</param>
    /// <param name="tokenLifetimeMinutes">Optional override for token validity in minutes.</param>
    public string GenerateJwtToken(IdentityUser user, IList<string> roles, int? tokenLifetimeMinutes = null)
    {
        var claims = GetClaims(user, roles);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        int expiresMinutes = tokenLifetimeMinutes
            ?? int.Parse(_configuration["Jwt:AccessTokenLifetimeMinutes"] ?? throw new InvalidOperationException("AccessTokenLifetimeMinutes not configured"));

        var expires = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        var handler = new JwtSecurityTokenHandler();

        return handler.WriteToken(token);
    }

    /// <summary>
    /// Helper to create claims for JWT.
    /// </summary>
    private static IEnumerable<Claim> GetClaims(IdentityUser user, IList<string> roles)
    {
        yield return new Claim(ClaimTypes.NameIdentifier, user.Id);
        yield return new Claim(ClaimTypes.Email, user.Email ?? string.Empty);
        yield return new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString());
        foreach (var role in roles)
            yield return new Claim(ClaimTypes.Role, role);
    }

    /// <summary>
    /// Maps IdentityUser and UserAccount to UserAuthenticatedDto.
    /// </summary>
    public UserAuthenticatedDto GetUserAuthenticatedDto(
        IdentityUser identityUser,
        UserAccount? userAccount,
        string token,
        IList<string> roles)
    {
        int expiresMinutes = int.Parse(
                _configuration["Jwt:AccessTokenLifetimeMinutes"] 
                ?? throw new InvalidOperationException("AccessTokenLifetimeMinutes not configured")
            );

        return new UserAuthenticatedDto
        {
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(expiresMinutes),
            UserId = identityUser.Id,
            Email = identityUser.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? nameof(UserRole.USER),
            FirstName = userAccount?.FirstName ?? string.Empty,
            LastName = userAccount?.LastName ?? string.Empty,
            PhoneNumber = identityUser.PhoneNumber ?? string.Empty
        };
    }
}
