using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Application.Interfaces;
using Domain.Enums;

namespace Application.Handlers.TaskTodoHandlers;

public class CreateTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    IUserAccountRepository userAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
    ) : IRequestHandler<CreateTaskTodoQuery, TaskTodoDto>
{
    private readonly ITaskTodoRepository _taskTodoRepository = taskTodoRepository;
    private readonly IUserAccountRepository _userAccountRepository = userAccountRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<TaskTodoDto> Handle(CreateTaskTodoQuery request, CancellationToken cancellationToken)
    {
        TaskTodo? taskTodoCreated = null;
        await _unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var userId = request.UserId;
                var userAccount = await _userAccountRepository.GetByIdAsync(userId, cancellationToken)
                    ?? throw new NotFoundException($"User with ID {userId} not found.");

                var priority = PriorityExtensions.FromString(request.CreateTaskTodoDto.Priority);
                var taskTodo = new TaskTodo
                {
                    Title = request.CreateTaskTodoDto.Title,
                    Description = request.CreateTaskTodoDto.Description,
                    Completed = request.CreateTaskTodoDto.Completed,
                    Priority = priority,
                    CreatedAt = DateTime.UtcNow,
                    UserAccountId = userId,
                    UserAccount = userAccount
                };

                taskTodoCreated = await _taskTodoRepository.AddAsync(taskTodo, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }
        }, cancellationToken);
        return _mapper.Map<TaskTodoDto>(taskTodoCreated!);
    }
}
