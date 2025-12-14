using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserAccountDtos;

/// <summary>
/// DTO used when registering a new user.
/// </summary>
public class SignInDto
{
    /// <summary>User's UserName (required).</summary>
    [Required]
    [StringLength(100)]
    public string UserName { get; set; } = string.Empty;
    
    /// <summary>User email address (required).</summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>User password (required). Minimum length enforced.</summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    /// <summary>User first name (required).</summary>
    [Required]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>User last name (required).</summary>
    [Required]
    public string LastName { get; set; } = string.Empty;

    /// <summary>User phone number (optional).</summary>
    [Phone]
    public string? PhoneNumber { get; set; }
}
