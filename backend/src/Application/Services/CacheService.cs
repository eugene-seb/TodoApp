using System.Text.Json;
using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IServices;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CacheService(
    IDistributedCache cache,
    IConfiguration configuration,
    ILogger<CacheService> logger
    ) : ICacheService
{
    public async Task<TaskTodoDto?> GetTaskTodoFromCache(
        string key,
        CancellationToken cancellationToken
    )
    {
        var cacheJson = await cache.GetStringAsync(key, cancellationToken);
        if (cacheJson is not null)
        {
            try
            {
                return JsonSerializer.Deserialize<TaskTodoDto>(cacheJson);
            }
            catch (JsonException ex)
            {
                logger.LogError(ex, "Failed to deserialize TaskTodoDto from cache for key {Key}", key);
                throw new InvalidOperationException("Cached TaskTodoDto could not be deserialized.", ex);
            }
        }
        else
        {
            logger.LogInformation("Cache missing for {Key}", key);
            return null;
        }
    }

    public async Task AddTaskTodoToCache(
        string key,
        TaskTodoDto taskTodoDto,
        CancellationToken cancellationToken
    )
    {
        var cacheExpiration = configuration["Cache:ExpirationCacheMinutes"]
            ?? throw new InvalidOperationException("Cache Expiration not configured");

        if (!double.TryParse(cacheExpiration, out var expirationMinutes))
            throw new InvalidOperationException("Cache Expiration is not a valid number");

        await cache.SetStringAsync(
            key: key,
            value: JsonSerializer.Serialize(taskTodoDto),
            options: new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(expirationMinutes) },
            token: cancellationToken);
    }

    public async Task DeleteTaskFromCache(
        string key,
        CancellationToken cancellationToken
    )
    {
        await cache.RemoveAsync(key, cancellationToken);
    }
}
