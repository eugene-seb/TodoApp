using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Application.Interfaces;

namespace Application.Handlers.TaskTodoHandlers;

public class CreateTaskTodoHandler(
    ITaskTodoRepository taskTodoRepository,
    IUserAccountRepository userAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
    ) : IRequestHandler<CreateTaskTodoQuery, TaskTodoDto>
{
    public async Task<TaskTodoDto> Handle(CreateTaskTodoQuery request, CancellationToken cancellationToken)
    {
        TaskTodo? taskTodoCreated = null;

        await unitOfWork.ExecuteWithStrategyAsync(async () =>
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var userId = request.UserId;
                var userAccount = await userAccountRepository.GetByIdAsync(userId, cancellationToken)
                    ?? throw new NotFoundException($"User with ID {userId} not found.");

                var taskTodo = mapper.Map<TaskTodo>(request.CreateTaskTodoDto);
                taskTodo.CreatedAt = DateTime.UtcNow;
                taskTodo.UserAccountId = userId;
                taskTodo.UserAccount = userAccount;

                taskTodoCreated = await taskTodoRepository.AddAsync(taskTodo, cancellationToken);
                await unitOfWork.CommitAsync(cancellationToken);
            }
            catch
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }
        }, cancellationToken);

        return mapper.Map<TaskTodoDto>(taskTodoCreated!);
    }
}
