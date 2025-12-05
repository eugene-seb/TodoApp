namespace Domain.Entities;

public class UserAccount
{
    public int Id { get; set; }

    public required string FirstName { get; set; }

    public string? LastName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<TaskTodo> TaskTodos { get; set; } = new List<TaskTodo>();
}
