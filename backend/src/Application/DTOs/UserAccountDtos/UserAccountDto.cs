using System;
using Domain.Entities;

namespace Application.DTOs.UserAccountDtos;

public class UserAccountDto
{
    public int Id { get; set; }

    public required string FirstName { get; set; }

    public string? LastName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public virtual IEnumerable<TaskTodo> TaskTodos { get; set; } = new List<TaskTodo>();
}
