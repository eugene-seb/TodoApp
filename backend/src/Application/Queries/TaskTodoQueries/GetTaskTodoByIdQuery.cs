using Application.DTOs.TaskTodoDtos;
using MediatR;

namespace Application.Queries.TaskTodoQueries;

public class GetTaskTodoByIdQuery(string userId, int taskId) : IRequest<TaskTodoDto>
{
    public string UserId { get; } = userId;
    public int TaskId { get; } = taskId;
}
