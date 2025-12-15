using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Exceptions;
using MediatR;
using Application.Interfaces;
using Application.Interfaces.IServices;

namespace Application.Handlers.TaskTodoHandlers;

public class UpdateTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    ICacheService cacheService,
    IUnitOfWork unitOfWork,
    IMapper mapper
    ) : IRequestHandler<UpdateTaskTodoQuery, Unit>
{
    public async Task<Unit> Handle(UpdateTaskTodoQuery request, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var taskTodo = await taskTodoRepository
                    .GetByIdAsync(
                        userId: request.UserId,
                        taskId: request.TaskId,
                        cancellationToken: cancellationToken)
                    ?? throw new NotFoundException("Task not found");

                mapper.Map(request.UpdateTaskTodoDto, taskTodo);
                taskTodo.UpdatedAt = DateTime.UtcNow;

                await taskTodoRepository.UpdateAsync(taskTodo, cancellationToken);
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
