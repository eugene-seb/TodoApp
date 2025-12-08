using Application.Interfaces.IRepositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class TaskTodoRepository : ITaskTodoRepository
{
    private readonly TodoAppDbContext _context;
    private readonly ILogger<TaskTodoRepository> _logger;

    public TaskTodoRepository(TodoAppDbContext context, ILogger<TaskTodoRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskTodo>> GetAllAsync()
    {
        return await _context.TaskTodos
                    .Include(t => t.UserAccount)
                    .ToListAsync();
    }

    public async Task<TaskTodo?> GetByIdAsync(int id)
    {
        return await _context.TaskTodos
                    .Include(t => t.UserAccount)
                    .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TaskTodo> AddAsync(TaskTodo taskTodo)
    {
        try
        {
            await _context.TaskTodos.AddAsync(taskTodo);
            await _context.SaveChangesAsync();

            return taskTodo;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add a task");
            throw;
        }
    }

    public async Task UpdateAsync(TaskTodo taskTodo)
    {
        try
        {
            _context.TaskTodos.Update(taskTodo);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to updated the task {taskTodo.Id}");
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var taskTodo = await _context.TaskTodos.FindAsync(id);
            if (taskTodo is not null)
            {
                _context.TaskTodos.Remove(taskTodo);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An Error occured while deleting the task {id}");
        }
    }
}
