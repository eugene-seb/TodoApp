using Application.Handlers.TaskTodoHandlers;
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
        builder.Services
            .AddAutoMapper(typeof(MappingProfiles).Assembly)

            // Enable the use of FluentValidation validators
            .AddFluentValidationAutoValidation()
            // Register the validators in the DI container
            .AddValidatorsFromAssemblyContaining<UserLogInDtoValidator>()
            .AddValidatorsFromAssemblyContaining<UserSignInDtoValidator>()
            .AddValidatorsFromAssemblyContaining<UserChangePasswordDtoValidator>()
            .AddValidatorsFromAssemblyContaining<CreateTaskTodoDtoValidator>()
            .AddValidatorsFromAssemblyContaining<UpdateTaskTodoDtoValidator>()

            // Register the handlers in the DI container
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetTaskTodoByIdHandler>());

        return builder;
    }
}
