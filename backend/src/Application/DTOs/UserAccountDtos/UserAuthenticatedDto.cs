namespace Application.DTOs.UserAccountDtos;

/// <summary>
/// DTO representing an authenticated user.
/// </summary>
public class UserAuthenticatedDto
{
    /// <summary>JWT access token issued to the authenticated user.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the token expires.</summary>
    public DateTime Expiration { get; set; }

    /// <summary>User's Id in DB.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>User email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>User first name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>User last name.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>User phone number.</summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>user's role</summary>
    public string Role { get; set; } = string.Empty;
}