using Application.DTOs.TaskTodoDtos;
using MediatR;

namespace Application.Queries;

public class GetAllTaskTodoQuery : IRequest<IEnumerable<TaskTodoDto>>
{
    public bool? Completed { get; set; }
    public string? Priority { get; set; }
    public string? Search { get; set; }

    public GetAllTaskTodoQuery(bool? completed = false, string? priority = null, string? search = null)
    {
        Completed = completed;
        Priority = priority;
        Search = search;
    }
}