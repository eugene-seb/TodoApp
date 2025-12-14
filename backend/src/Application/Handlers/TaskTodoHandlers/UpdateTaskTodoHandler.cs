using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Exceptions;
using MediatR;
using Application.Interfaces;
using Domain.Enums;

namespace Application.Handlers.TaskTodoHandlers;

public class UpdateTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
    ) : IRequestHandler<UpdateTaskTodoQuery, Unit>
{
    private readonly ITaskTodoRepository _taskTodoRepository = taskTodoRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<Unit> Handle(UpdateTaskTodoQuery request, CancellationToken cancellationToken)
    {
        await _unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var taskTodo = await _taskTodoRepository
                    .GetByIdAsync(
                        userId: request.UserId,
                        taskId: request.TaskId,
                        cancellationToken: cancellationToken)
                    ?? throw new NotFoundException("Task not found");

                if (taskTodo.UserAccountId != request.UserId)
                    throw new UnauthorizedException("Can't access that task.");

                _mapper.Map(request.UpdateTaskTodoDto, taskTodo);

                taskTodo.UpdatedAt = DateTime.UtcNow;

                await _taskTodoRepository.UpdateAsync(taskTodo, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }
        }, cancellationToken);
        return Unit.Value;
    }
}
