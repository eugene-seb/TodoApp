using Application.DTOs.UserAccountDtos;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Interfaces.IServices;

public interface IAuthService
{
    public string GenerateJwtToken(
        IdentityUser user, 
        IList<string> roles, 
        int? tokenValidityHours = null
    );

    public UserAuthenticatedDto GetUserAuthenticatedDto(
        IdentityUser identityUser,
        UserAccount? userAccount,
        string token,
        IList<string> roles
    );
}
