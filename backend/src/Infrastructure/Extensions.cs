using System.Text;
using Application.Interfaces.IRepositories;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Application.Interfaces;
using Domain.Enums;

namespace Infrastructure;

/// <summary>
/// Extension methods for configuring infrastructure services.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Adds all infrastructure services to the application builder.
    /// </summary>
    public static IHostApplicationBuilder AddInfrastructureLayer(this IHostApplicationBuilder builder)
    {
        AddDatabase(builder);
        AddCache(builder);
        AddIdentityAndAuthentication(builder);
        AddRepositories(builder);

        return builder;
    }

    /// <summary>
    /// Configures the PostgreSQL DbContext.
    /// </summary>
    private static void AddDatabase(IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDbContext<TodoAppDbContext>("TodoAppDb");
    }

    /// <summary>
    /// Configures Redis distributed cache.
    /// </summary>
    private static void AddCache(IHostApplicationBuilder builder)
    {
        builder.AddRedisDistributedCache("redis");
    }

    /// <summary>
    /// Configures Identity, JWT authentication, and authorization.
    /// </summary>
    private static void AddIdentityAndAuthentication(IHostApplicationBuilder builder)
    {
        builder.Services
            .AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
                options.Lockout.MaxFailedAccessAttempts = 5;

                // User settings
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<TodoAppDbContext>()
            .AddDefaultTokenProviders();

        // JWT Authentication
        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]
                            ?? throw new InvalidOperationException("JWT Key not configured")))
                };
            });

        builder.Services.AddAuthorization();
    }

    /// <summary>
    /// Registers repositories and UnitOfWork for dependency injection.
    /// </summary>
    private static void AddRepositories(IHostApplicationBuilder builder)
    {
        builder.Services
            .AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped<IUserAccountRepository, UserAccountRepository>()
            .AddScoped<ITaskTodoRepository, TaskTodoRepository>();
    }

    /// <summary>
    /// Seeds all roles defined in the UserRole enum into the database.
    /// </summary>
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var roleName in Enum.GetNames<UserRole>())
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}
