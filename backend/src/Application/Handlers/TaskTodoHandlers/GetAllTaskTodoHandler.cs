using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using MediatR;

namespace Application.Handlers.TaskTodoHandlers;

public class GetAllTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    IMapper mapper
    ) : IRequestHandler<GetAllTaskTodoQuery, IEnumerable<TaskTodoDto>>
{
    public async Task<IEnumerable<TaskTodoDto>> Handle(GetAllTaskTodoQuery request, CancellationToken cancellationToken)
    {
        var taskTodos = await taskTodoRepository.GetAllAsync(
            userId: request.UserId,
            completed: request.Completed,
            priority: request.Priority,
            search: request.Search,
            cancellationToken: cancellationToken);

        return mapper.Map<IEnumerable<TaskTodoDto>>(taskTodos);
    }
}
