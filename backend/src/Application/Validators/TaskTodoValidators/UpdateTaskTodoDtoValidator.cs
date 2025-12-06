using System;
using Application.DTOs.TaskTodoDtos;
using FluentValidation;

namespace Application.Validators.TaskTodoValidators;

public class UpdateTaskTodoDtoValidator : AbstractValidator<UpdateTaskTodoDto>
{
    public UpdateTaskTodoDtoValidator()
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
    }
}
