using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface ITaskTodoRepository
{
    Task<IEnumerable<TaskTodo>> GetAllAsync(bool? completed, string? priority, string? search, CancellationToken cancellationToken);

    Task<TaskTodo?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<TaskTodo> AddAsync(TaskTodo taskTodo, CancellationToken cancellationToken);

    Task UpdateAsync(TaskTodo taskTodo, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
