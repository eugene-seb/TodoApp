using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using MediatR;

namespace Application.Handlers.TaskTodoHandlers;

using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

public class GetAllTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    IDistributedCache cache,
    ILogger<GetAllTaskTodoHandler> logger,
    IMapper mapper
    ) : IRequestHandler<GetAllTaskTodoQuery, IEnumerable<TaskTodoDto>>
{
    private readonly ITaskTodoRepository _taskTodoRepository = taskTodoRepository;
    private readonly IDistributedCache _cache = cache;
    private readonly ILogger<GetAllTaskTodoHandler> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<IEnumerable<TaskTodoDto>> Handle(GetAllTaskTodoQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"tasks:{request.UserId}:{request.Completed}:{request.Priority}:{request.Search}";
        var cacheJson = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (cacheJson is not null)
        {
            return JsonSerializer.Deserialize<IEnumerable<TaskTodoDto>>(cacheJson)
                ?? throw new InvalidOperationException("Cached TaskTodoDto list could not be deserialized.");
        }

        _logger.LogInformation($"Cache miss for {cacheKey}");

        var taskTodos = await _taskTodoRepository.GetAllAsync(
            userId: request.UserId,
            completed: request.Completed,
            priority: request.Priority,
            search: request.Search,
            cancellationToken: cancellationToken);

        var resultDtos = _mapper.Map<IEnumerable<TaskTodoDto>>(taskTodos);

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(resultDtos),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) },
            cancellationToken);

        return resultDtos;
    }
}
