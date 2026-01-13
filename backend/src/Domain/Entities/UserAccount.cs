namespace Domain.Entities;

public class UserAccount
{
    public string Id { get; set; } = null!;

    public required string FirstName { get; set; }

    public string? LastName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<TaskTodo> TaskTodos { get; set; } = [];
}
