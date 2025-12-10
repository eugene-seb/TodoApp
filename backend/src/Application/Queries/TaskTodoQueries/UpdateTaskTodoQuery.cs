using System;
using Application.DTOs.TaskTodoDtos;
using MediatR;

namespace Application.Queries.TaskTodoQueries;

public class UpdateTaskTodoQuery(string userId, int taskId, UpdateTaskTodoDto updateTaskTodoDto) : IRequest<Unit>
{
    public string UserId { get; } = userId;
    public int TaskId { get; } = taskId;
    public UpdateTaskTodoDto UpdateTaskTodoDto { get; } = updateTaskTodoDto;
}
