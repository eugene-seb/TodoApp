using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using Domain.Exceptions;
using MediatR;
using Application.Interfaces;

namespace Application.Handlers.TaskTodoHandlers;

public class DeleteTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<DeleteTaskTodoQuery, Unit>
{
    private readonly ITaskTodoRepository _taskTodoRepository = taskTodoRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(DeleteTaskTodoQuery request, CancellationToken cancellationToken)
    {
        await _unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var userId = request.UserId;
                var taskId = request.TaskId;
                var taskTodo = await _taskTodoRepository
                    .GetByIdAsync(
                        userId: userId,
                        taskId: taskId,
                        cancellationToken: cancellationToken)
                    ?? throw new NotFoundException("Task not found");

                if (taskTodo.UserAccountId != userId)
                    throw new UnauthorizedException("Can't access that task.");

                await _taskTodoRepository.DeleteAsync(
                    userId: userId,
                    taskId: taskId,
                    cancellationToken: cancellationToken);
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
