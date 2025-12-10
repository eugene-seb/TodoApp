using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserAccountDtos;

/// <summary>
/// DTO used for user login requests.
/// </summary>
public class UserLogInDto
{
    /// <summary>User email (required).</summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>User password (required).</summary>
    [Required]
    [PasswordPropertyText]
    public string Password { get; set; } = string.Empty;
}