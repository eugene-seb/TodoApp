using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using Domain.Exceptions;
using MediatR;
using Application.Interfaces;
using Application.Interfaces.IServices;

namespace Application.Handlers.TaskTodoHandlers;

public class DeleteTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    ICacheService cacheService,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<DeleteTaskTodoQuery, Unit>
{
    public async Task<Unit> Handle(DeleteTaskTodoQuery request, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var userId = request.UserId;
                var taskId = request.TaskId;
                var taskTodo = await taskTodoRepository
                    .GetByIdAsync(
                        userId: userId,
                        taskId: taskId,
                        cancellationToken: cancellationToken)
                    ?? throw new NotFoundException("Task not found");

                if (taskTodo.UserAccountId != userId)
                    throw new UnauthorizedException("Can't access that task.");

                await taskTodoRepository.DeleteAsync(
                    userId: userId,
                    taskId: taskId,
                    cancellationToken: cancellationToken);
                await unitOfWork.CommitAsync(cancellationToken);

                await cacheService.DeleteTaskFromCache(
                    userId: request.UserId,
                    taskId: request.TaskId,
                    cancellationToken: cancellationToken
                );
            }
            catch
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }
        }, cancellationToken);
        return Unit.Value;
    }
}
