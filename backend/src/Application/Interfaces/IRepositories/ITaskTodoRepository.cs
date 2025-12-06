using System;
using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface ITaskTodoRepository
{
    Task<IEnumerable<TaskTodo>> GetAllAsync();

    Task<TaskTodo?> GetByIdAsync(int id);

    Task<TaskTodo> AddAsync(TaskTodo taskTodo);

    Task UpdateAsync(TaskTodo taskTodo);

    Task DeleteAsync(int id);
}
