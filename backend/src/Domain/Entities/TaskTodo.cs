using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Entities;

public class TaskTodo
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; }

    public bool Completed { get; set; }

    [Column(TypeName = "nvarchar(20)")]
    public required Priority Priority { get; set; } = Priority.Low;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string UserAccountId { get; set; } = null!;

    public virtual UserAccount UserAccount { get; set; } = null!;

    public TaskTodo()
    {
        UpdatedAt = CreatedAt;
    }
}
