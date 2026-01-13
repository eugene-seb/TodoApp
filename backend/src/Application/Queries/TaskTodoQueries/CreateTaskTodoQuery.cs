using Application.DTOs.TaskTodoDtos;
using MediatR;

namespace Application.Queries.TaskTodoQueries;

public class CreateTaskTodoQuery(string userId, CreateTaskTodoDto createTaskTodoDto) : IRequest<TaskTodoDto>
{
    public string UserId { get; } = userId;

    public CreateTaskTodoDto CreateTaskTodoDto { get; } = createTaskTodoDto;
}
