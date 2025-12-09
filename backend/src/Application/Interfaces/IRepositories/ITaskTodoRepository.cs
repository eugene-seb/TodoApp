using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface ITaskTodoRepository
{
    Task<IEnumerable<TaskTodo>> GetAllAsync(string userId, bool? completed, string? priority, string? search, CancellationToken cancellationToken);

    Task<TaskTodo?> GetByIdAsync(string userId, int taskId, CancellationToken cancellationToken);

    Task<TaskTodo> AddAsync(TaskTodo taskTodo, CancellationToken cancellationToken);

    Task UpdateAsync(TaskTodo taskTodo, CancellationToken cancellationToken);

    Task DeleteAsync(string userId, int taskId, CancellationToken cancellationToken);
}
