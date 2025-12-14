using Application.DTOs.UserAccountDtos;
using Application.Interfaces.IRepositories;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Queries.AuthenticationQueries;
using Application.Interfaces.IServices;

namespace Application.Handlers.AuthenticationHandlers;

public class SignInHandler(
    IUserAccountRepository userAccountRepository,
    IUnitOfWork unitOfWork,
    UserManager<IdentityUser> userManager,
    IAuthService authService,
    ILogger<SignInHandler> logger
    ) : IRequestHandler<SignInQuery, UserAuthenticatedDto>
{
    /// <summary>
    /// Repository for accessing user account domain data.
    /// </summary>
    private readonly IUserAccountRepository _userAccountRepository = userAccountRepository;

    /// <summary>
    /// Unit of work for transaction management.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <summary>
    /// ASP.NET Identity user manager for authentication operations.
    /// </summary>
    private readonly UserManager<IdentityUser> _userManager = userManager;

    /// <summary>
    /// Service for authentication logic (JWT generation, user mapping, etc).
    /// </summary>
    private readonly IAuthService _authService = authService;

    /// <summary>
    /// Logger for authentication events.
    /// </summary>
    private readonly ILogger<SignInHandler> _logger = logger;

    /// <summary>
    /// Registers a new user and returns authentication info.
    /// </summary>
    /// <param name="userSignInDto">Registration data.</param>
    /// <returns>User authentication DTO with JWT token.</returns>
    public async Task<UserAuthenticatedDto> Handle(SignInQuery request, CancellationToken cancellationToken)
    {
        var signInDto = request.SignInDto;
        // Create Identity user object from registration data
        var user = new IdentityUser
        {
            UserName = signInDto.UserName,
            Email = signInDto.Email,
            PhoneNumber = signInDto.PhoneNumber
        };

        // Attempt to create user in Identity system
        var result = await _userManager
            .CreateAsync(user: user, signInDto.Password);

        if (!result.Succeeded)
            throw new InvalidOperationException("User registration failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        // Assign default role to new user
        await _userManager
            .AddToRoleAsync(
                user: user,
                role: nameof(UserRole.USER)
            );
        _logger.LogInformation("User {Email} registered successfully", signInDto.Email);

        UserAccount? userAccount = null;
        UserAuthenticatedDto? resultDto = null;
        await _unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken: cancellationToken);
            try
            {
                // Create domain user account entity
                userAccount = new UserAccount
                {
                    Id = user.Id,
                    FirstName = signInDto.FirstName,
                    LastName = signInDto.LastName,
                    CreatedAt = DateTime.UtcNow
                };
                await _userAccountRepository
                    .AddAsync(
                            userAccount: userAccount,
                            cancellationToken: cancellationToken
                            );
                await _unitOfWork.CommitAsync(cancellationToken: cancellationToken);

                // Retrieve roles and generate JWT token
                var roles = await _userManager.GetRolesAsync(user);
                var token = _authService.GenerateJwtToken(user, roles);

                // Map to authentication DTO
                resultDto = _authService.GetUserAuthenticatedDto(
                        identityUser: user,
                        userAccount: userAccount,
                        token: token,
                        roles: roles
                    );
            }
            catch
            {
                // Rollback transaction on error
                await _unitOfWork.RollbackAsync(cancellationToken: cancellationToken);
                throw;
            }
        }, cancellationToken);
        return resultDto!;
    }
}
