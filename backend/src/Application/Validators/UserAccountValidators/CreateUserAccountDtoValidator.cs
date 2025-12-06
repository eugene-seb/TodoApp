using System;
using Application.DTOs.UserAccountDtos;
using FluentValidation;

namespace Application.Validators.UserAccountValidators;

public class CreateUserAccountDtoValidator : AbstractValidator<CreateUserAccountDto>
{
    public CreateUserAccountDtoValidator()
    {
        RuleFor(t => t.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(t => t.LastName)
            .MaximumLength(100);
    }
}
