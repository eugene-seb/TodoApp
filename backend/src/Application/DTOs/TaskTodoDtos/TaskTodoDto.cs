using System;
using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.TaskTodoDtos;

public class TaskTodoDto
{
    public int Id { get; set; }

    public required string Title { get; set; } = string.Empty;

    public string? Description { get; set; } = string.Empty;

    public bool Completed { get; set; }

    public required Priority Priority { get; set; } = Priority.Low;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public required int UserAccountId { get; set; }
}
