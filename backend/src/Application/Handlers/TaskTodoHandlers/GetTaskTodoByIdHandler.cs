using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Exceptions;
using MediatR;

namespace Application.Handlers.TaskTodoHandlers;

public class GetTaskTodoByIdHandler(
    ITaskTodoRepository taskTodoRepository,
    IMapper mapper
    ) : IRequestHandler<GetTaskTodoByIdQuery, TaskTodoDto>
{
    private readonly ITaskTodoRepository _taskTodoRepository = taskTodoRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<TaskTodoDto> Handle(GetTaskTodoByIdQuery request, CancellationToken cancellationToken)
    {
        var taskTodo = await _taskTodoRepository
            .GetByIdAsync(
                userId: request.UserId,
                taskId: request.TaskId,
                cancellationToken: cancellationToken)
            ?? throw new NotFoundException($"Task not found: Id {request.TaskId}");

        return _mapper.Map<TaskTodoDto>(taskTodo);
    }
}
