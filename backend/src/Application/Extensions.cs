using Application.DTOs.UserAccountDtos;
using Application.Validators.TaskTodoValidators;
using Application.Validators.UserAccountValidators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Application;

public static class Extensions
{
    public static IHostApplicationBuilder AddApplicationLayer(this IHostApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

        // Enable the use of FluentValidation validators
        builder.Services.AddFluentValidationAutoValidation();
        // Register the validators in the DI container
        builder.Services.AddValidatorsFromAssemblyContaining<CreateUserAccountDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<UpdateUserAccountDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskTodoDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<UpdateTaskTodoDtoValidator>();

        return builder;
    }
}
