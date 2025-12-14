using Application.DTOs.UserAccountDtos;
using Application.Interfaces.IRepositories;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Application.Queries.AuthenticationQueries;
using Domain.Exceptions;
using Application.Interfaces.IServices;
using Microsoft.Extensions.Logging;

namespace Application.Handlers.AuthenticationHandlers;

public class LogInHandler(
    IUserAccountRepository userAccountRepository,
    UserManager<IdentityUser> userManager,
    IAuthService authService,
    ILogger<LogInHandler> logger
    ) : IRequestHandler<LogInQuery, UserAuthenticatedDto>
{private readonly ILogger<LogInHandler> _logger = logger;
    /// <summary>
    /// Repository for accessing user account domain data.
    /// </summary>
    private readonly IUserAccountRepository _userAccountRepository = userAccountRepository;

    /// <summary>
    /// ASP.NET Identity user manager for authentication operations.
    /// </summary>
    private readonly UserManager<IdentityUser> _userManager = userManager;

    /// <summary>
    /// Service for authentication logic (JWT generation, user mapping, etc).
    /// </summary>
    private readonly IAuthService _authService = authService;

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
        var token = _authService.GenerateJwtToken(user, roles);

        // Get domain user account info
        var userAccount = await _userAccountRepository
            .GetByIdAsync(
                id: user.Id,
                cancellationToken: cancellationToken
            );
            _logger.LogInformation($"{userAccount?.FirstName ?? "nn-null"} {user.Id}");

        // Map to authentication DTO
        return _authService.GetUserAuthenticatedDto(
                    identityUser: user,
                    userAccount: userAccount,
                    token: token,
                    roles: roles
                );
    }
}
