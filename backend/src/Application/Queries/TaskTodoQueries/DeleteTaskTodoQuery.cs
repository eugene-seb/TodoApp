using System;
using MediatR;

namespace Application.Queries.TaskTodoQueries;

public class DeleteTaskTodoQuery(string userId, int taskId) : IRequest<Unit>
{
    public string UserId { get; } = userId;
    public int TaskId { get; } = taskId;
}
