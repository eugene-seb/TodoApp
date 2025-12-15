using Application.Handlers.AuthenticationHandlers;
using Application.Handlers.TaskTodoHandlers;
using Application.Interfaces.IServices;
using Application.Services;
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
            .AddValidatorsFromAssemblyContaining<LogInDtoValidator>()
            .AddValidatorsFromAssemblyContaining<SignInDtoValidator>()
            .AddValidatorsFromAssemblyContaining<ChangePasswordDtoValidator>()
            .AddValidatorsFromAssemblyContaining<CreateTaskTodoDtoValidator>()
            .AddValidatorsFromAssemblyContaining<UpdateTaskTodoDtoValidator>()

            // Register the services in the DI container
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<ICacheService, CacheService>()

            // Register the authentication handlers in the DI container
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<LogInHandler>())
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<SignInHandler>())
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<ChangePasswordHandler>())
            // Register the task handlers in the DI container
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateTaskTodoHandler>())
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<UpdateTaskTodoHandler>())
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<DeleteTaskTodoHandler>())
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetAllTaskTodoHandler>())
            .AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetTaskTodoByIdHandler>());

        return builder;
    }
}
