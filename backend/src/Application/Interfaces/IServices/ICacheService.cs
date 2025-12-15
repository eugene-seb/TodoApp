using Application.DTOs.TaskTodoDtos;

namespace Application.Interfaces.IServices;

public interface ICacheService
{
    public Task<TaskTodoDto?> GetTaskTodoFromCache(
        string key,
        CancellationToken cancellationToken
    );

    public Task AddTaskTodoToCache(
        string key,
        TaskTodoDto taskTodoDto,
        CancellationToken cancellationToken
    );

    public Task DeleteTaskFromCache(
        string key,
        CancellationToken cancellationToken
    );
}
