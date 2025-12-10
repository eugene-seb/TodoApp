using Application.DTOs.TaskTodoDtos;
using MediatR;

namespace Application.Queries.TaskTodoQueries;

public class GetAllTaskTodoQuery(
    string userId,
    bool? completed = false,
    string? priority = null,
    string? search = null)
    : IRequest<IEnumerable<TaskTodoDto>>
{
    public string UserId { get; } = userId;
    public bool? Completed { get; } = completed;
    public string? Priority { get; } = priority;
    public string? Search { get; } = search;
}