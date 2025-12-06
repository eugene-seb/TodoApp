using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserAccountDtos;

public class CreateUserAccountDto
{
    [Required]
    public required string FirstName { get; set; }

    public string? LastName { get; set; } = string.Empty;
}