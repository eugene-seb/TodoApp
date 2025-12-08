using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries;
using AutoMapper;
using Domain.Entities;
using MediatR;
using RestaurantReservation.Application.Interfaces;

namespace Application.Handlers.TaskTodoHandlers;

public class GetAllTaskTodoHandler : IRequestHandler<GetAllTaskTodoQuery, IEnumerable<TaskTodoDto>>
{
    private readonly ITaskTodoRepository _taskTodoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllTaskTodoHandler(ITaskTodoRepository taskTodoRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _taskTodoRepository = taskTodoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaskTodoDto>> Handle(GetAllTaskTodoQuery request, CancellationToken cancellationToken)
    {
        var taskTodos = await _taskTodoRepository.GetAllAsync(request.Completed, request.Priority, request.Search, cancellationToken);
        return _mapper.Map<IEnumerable<TaskTodoDto>>(taskTodos);
    }
}
