using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserAccountDtos;

public class UpdateUserAccountDto
{
    [Required]
    public required string FirstName { get; set; }

    public string? LastName { get; set; } = string.Empty;
}
