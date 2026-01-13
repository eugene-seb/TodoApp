using Application.DTOs.TaskTodoDtos;

namespace Application.Interfaces.IServices;

public interface ICacheService
{
    public Task<TaskTodoDto?> GetTaskTodoFromCache(
        int taskId,
        string userId,
        CancellationToken cancellationToken
    );

    public Task AddTaskTodoToCache(
        int taskId,
        string userId,
        TaskTodoDto taskTodoDto,
        CancellationToken cancellationToken
    );

    public Task DeleteTaskFromCache(
        int taskId,
        string userId,
        CancellationToken cancellationToken
    );
}
