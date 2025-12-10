using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserAccountDtos;

/// <summary>
/// DTO used to change an authenticated user's password.
/// </summary>
public class UserChangePasswordDto
{
    /// <summary>Current password (required).</summary>
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>New password (required). Minimum length enforced.</summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string NewPassword { get; set; } = string.Empty;
}