using MediatR;
using Microsoft.AspNetCore.Identity;
using Application.Queries.AuthenticationQueries;

namespace Application.Handlers.AuthenticationHandlers;

public class ChangePasswordHandler(UserManager<IdentityUser> userManager) 
    : IRequestHandler<ChangePasswordQuery, IdentityResult>
{
    /// <summary>
    /// ASP.NET Identity user manager for authentication operations.
    /// </summary>
    private readonly UserManager<IdentityUser> _userManager = userManager;

    /// <summary>
    /// Changes the password for a user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <param name="currentPassword">Current password.</param>
    /// <param name="newPassword">New password.</param>
    /// <returns>Identity result indicating success or failure.</returns>
    public async Task<IdentityResult> Handle(ChangePasswordQuery request, CancellationToken cancellationToken)
    {
        var changePasswordDto = request.UserChangePasswordDto;
        // Find user by ID
        var user = await _userManager.FindByIdAsync(userId: request.UserId);
        if (user is null || changePasswordDto is null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        // Attempt password change
        return await _userManager
            .ChangePasswordAsync(
                user: user,
                currentPassword: changePasswordDto.CurrentPassword,
                newPassword: changePasswordDto.NewPassword
            );
    }
}
