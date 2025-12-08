using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries;
using AutoMapper;
using Domain.Exceptions;
using MediatR;

namespace Application.Handlers.TaskTodoHandlers;

public class GetTaskTodoByIdHandler : IRequestHandler<GetTaskTodoByIdQuery, TaskTodoDto>
{
    private readonly ITaskTodoRepository _taskTodoRepository;
    private readonly IMapper _mapper;

    public GetTaskTodoByIdHandler(ITaskTodoRepository taskTodoRepository, IMapper mapper)
    {
        _taskTodoRepository = taskTodoRepository;
        _mapper = mapper;
    }

    public async Task<TaskTodoDto> Handle(GetTaskTodoByIdQuery request, CancellationToken cancellationToken)
    {
        var taskTodo = await _taskTodoRepository.GetByIdAsync(request.Id, cancellationToken);

        if (taskTodo is null)
            throw new NotFoundException($"Task not found: Id {request.Id}");

        return _mapper.Map<TaskTodoDto>(taskTodo);
    }
}
