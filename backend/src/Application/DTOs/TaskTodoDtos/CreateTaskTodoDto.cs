using System;
using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.TaskTodoDtos;

public class CreateTaskTodoDto
{
    [Required]
    public required string Title { get; set; }

    public string? Description { get; set; } = string.Empty;

    [Required]
    public bool Completed { get; set; }

    [Required]
    public required Priority Priority { get; set; } = Priority.Low;

    [Required]
    public required int UserAccountId { get; set; }
}
