using System;
using Application.DTOs.TaskTodoDtos;
using Domain.Enums;
using FluentValidation;

namespace Application.Validators.TaskTodoValidators;

public class CreateTaskTodoDtoValidator : AbstractValidator<TaskTodoDto>
{
    public CreateTaskTodoDtoValidator()
    {
        RuleFor(t => t.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(t => t.Description)
            .MaximumLength(1000);

        RuleFor(t => t.completed)
            .NotNull();

        RuleFor(t => t.Priority)
            .NotNull()
            .IsInEnum();

        RuleFor(t => t.UserAccountId)
            .GreaterThan(0);
    }
}
