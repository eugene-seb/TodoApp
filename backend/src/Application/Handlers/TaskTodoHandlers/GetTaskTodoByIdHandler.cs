using System.Text.Json;
using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Application.Handlers.TaskTodoHandlers;

public class GetTaskTodoByIdHandler(
    ITaskTodoRepository taskTodoRepository,
    IDistributedCache cache,
    ILogger<GetAllTaskTodoHandler> logger,
    IMapper mapper
    ) : IRequestHandler<GetTaskTodoByIdQuery, TaskTodoDto>
{
    private readonly ITaskTodoRepository _taskTodoRepository = taskTodoRepository;
    private readonly ILogger<GetAllTaskTodoHandler> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<TaskTodoDto> Handle(GetTaskTodoByIdQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = $"task:{request.UserId}";
        var cacheJson = await cache.GetStringAsync(cacheKey, token: cancellationToken);
        if (cacheJson is not null)
        {
            return JsonSerializer.Deserialize<TaskTodoDto>(cacheJson) 
                ?? throw new InvalidOperationException("Cached TaskTodoDto could not be deserialized.");
        }

        _logger.LogInformation($"Cache missing for {cacheKey}");
        
        var taskTodo = await _taskTodoRepository
            .GetByIdAsync(
                userId: request.UserId,
                taskId: request.TaskId,
                cancellationToken: cancellationToken)
            ?? throw new NotFoundException($"Task not found: Id {request.TaskId}");

        var taskTodoDto = _mapper.Map<TaskTodoDto>(taskTodo);

        await cache.SetStringAsync(
            key: cacheKey, 
            value: JsonSerializer.Serialize(taskTodoDto), 
            options: new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) }, 
            token: cancellationToken);

        return taskTodoDto;
    }
}
