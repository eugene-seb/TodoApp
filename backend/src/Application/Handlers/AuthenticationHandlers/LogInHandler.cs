using Application.DTOs.UserAccountDtos;
using Application.Interfaces.IRepositories;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Application.Queries.AuthenticationQueries;
using Domain.Exceptions;

namespace Application.Handlers.AuthenticationHandlers;

public class LogInHandler(
    IUserAccountRepository userAccountRepository,
    UserManager<IdentityUser> userManager,
    IConfiguration configuration
    ) : IRequestHandler<LogInQuery, UserAuthenticatedDto>
{
    /// <summary>
    /// Repository for accessing user account domain data.
    /// </summary>
    private readonly IUserAccountRepository _userAccountRepository = userAccountRepository;

    /// <summary>
    /// ASP.NET Identity user manager for authentication operations.
    /// </summary>
    private readonly UserManager<IdentityUser> _userManager = userManager;

    /// <summary>
    /// Application configuration for JWT and other settings.
    /// </summary>
    private readonly IConfiguration _configuration = configuration;

    /// <summary>
    /// Default token validity in hours.
    /// </summary>
    private const int DEFAULT_TOKEN_VALIDITY = 2;

    /// <summary>
    /// Authenticates a user and returns authentication info.
    /// </summary>
    /// <param name="signInDto">Login credentials.</param>
    /// <returns>User authentication DTO with JWT token, or null if authentication fails.</returns>
    public async Task<UserAuthenticatedDto> Handle(LogInQuery request, CancellationToken cancellationToken)
    {
        var signInDto = request.UserLogInDto;
        // Find user by email
        var user = await _userManager.FindByEmailAsync(email: signInDto.Email);
        // Validate password
        if (user == null || !await _userManager.CheckPasswordAsync(user, signInDto.Password))
        {
            throw new UnauthorizedException("Email or password incorrect");
        }

        // Retrieve roles and generate JWT token
        var roles = await _userManager.GetRolesAsync(user: user);
        var token = GenerateJwtToken(user, roles);

        // Get domain user account info
        var userAccount = await _userAccountRepository
            .GetByIdAsync(
                id: user.Id,
                cancellationToken: cancellationToken
            );

        // Map to authentication DTO
        return GetUserAuthenticatedDto(
                    identityUser: user,
                    userAccount: userAccount,
                    token: token,
                    roles: roles
                );
    }

    /// <summary>
    /// Generates a JWT token for the specified user and roles.
    /// </summary>
    /// <param name="user">Identity user.</param>
    /// <param name="roles">List of user roles.</param>
    /// <returns>JWT token string.</returns>
    private string GenerateJwtToken(IdentityUser user, IList<string> roles)
    {
        // Build claims for JWT
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Add role claims
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // Get signing key from configuration
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Determine token expiration
        var expiresHours = DEFAULT_TOKEN_VALIDITY;
        if (int.TryParse(_configuration["Jwt:ExpiresInHours"], out var configuredHours) && configuredHours > 0)
        {
            expiresHours = configuredHours;
        }

        var expires = DateTime.UtcNow.AddHours(expiresHours);

        // Create JWT token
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
    /// Maps IdentityUser and UserAccount to UserAuthenticatedDto.
    /// </summary>
    /// <param name="identityUser">Identity user.</param>
    /// <param name="userAccount">Domain user account.</param>
    /// <param name="token">JWT token string.</param>
    /// <param name="roles">List of user roles.</param>
    /// <returns>User authentication DTO.</returns>
    private UserAuthenticatedDto GetUserAuthenticatedDto(
        IdentityUser identityUser,
        UserAccount? userAccount,
        string token,
        IList<string> roles)
    {
        // Map all relevant user and account info to DTO
        return new UserAuthenticatedDto
        {
            Token = token,
            Expiration = DateTime.UtcNow.AddHours(int.TryParse(_configuration["Jwt:ExpiresInHours"], out var h) && h > 0 ? h : DEFAULT_TOKEN_VALIDITY),
            UserId = identityUser.Id,
            Email = identityUser.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? nameof(UserRole.USER),
            FirstName = userAccount?.FirstName ?? string.Empty,
            LastName = userAccount?.LastName ?? string.Empty,
            PhoneNumber = identityUser.PhoneNumber ?? string.Empty
        };
    }

}
