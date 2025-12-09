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

    public async Task<IEnumerable<TaskTodo>> GetAllAsync(string userId, bool? completed, string? priority, string? search, CancellationToken cancellationToken)
    {
        var query = _context.TaskTodos.AsQueryable();

        query = query.Where(t => t.UserAccountId == userId);

        if (completed is not null)
            query = query.Where(t => t.Completed == completed);

        if (!string.IsNullOrEmpty(priority))
            query = query.Where(t => t.Priority.ToString() == priority);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(t => t.Title.Contains(search));

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<TaskTodo?> GetByIdAsync(string userId, int taskId, CancellationToken cancellationToken)
    {
        return await _context.TaskTodos
                    .Include(t => t.UserAccount)
                    .FirstOrDefaultAsync(
                        t => t.Id == taskId && t.UserAccountId == userId,
                        cancellationToken
                    );
    }

    public async Task<TaskTodo> AddAsync(TaskTodo taskTodo, CancellationToken cancellationToken)
    {
        try
        {
            await _context.TaskTodos.AddAsync(taskTodo, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return taskTodo;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add a task");
            throw;
        }
    }

    public async Task UpdateAsync(TaskTodo taskTodo, CancellationToken cancellationToken)
    {
        try
        {
            _context.TaskTodos.Update(taskTodo);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to updated the task {taskTodo.Id}");
            throw;
        }
    }

    public async Task DeleteAsync(string userId, int taskId, CancellationToken cancellationToken)
    {
        try
        {
            var taskTodo = await _context.TaskTodos
                .FirstOrDefaultAsync(
                    t => t.Id == taskId && t.UserAccountId == userId, 
                    cancellationToken);
            if (taskTodo is not null)
            {
                _context.TaskTodos.Remove(taskTodo);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An Error occured while deleting the task {taskId}");
        }
    }
}
