using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Entities;

public class TaskTodo
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; } = string.Empty;

    public bool completed { get; set; }

    [Column(TypeName = "nvarchar(20)")]
    public required Priority Priority { get; set; } = Priority.Low;

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }

    public required int UserAccountId { get; set; }

    public virtual UserAccount UserAccount { get; set; }  = null!;

    public TaskTodo()
    {
        UpdatedAt = CreatedAt;
    }
}
