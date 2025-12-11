using Microsoft.AspNetCore.Http;
using System.Threading.RateLimiting;

namespace API.Middleware;

/// <summary>
/// Provides extension methods for adding rate limiting middleware to the application.
/// </summary>
public static class RateLimitingExtensions
{
    /// <summary>
    /// Adds a basic fixed-window rate limiting policy to the service collection.
    /// Limits each IP to 100 requests per minute globally.
    /// </summary>
    /// <param name="services">The service collection to add the rate limiter to.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddBasicRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100, // max requests
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }
                )
            );
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });
        return services;
    }
}
