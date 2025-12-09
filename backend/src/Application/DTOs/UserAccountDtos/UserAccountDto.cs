namespace Application.DTOs.UserAccountDtos;

public class UserAccountDto
{
    public required string Id { get; set; }

    public required string FirstName { get; set; }

    public string? LastName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
