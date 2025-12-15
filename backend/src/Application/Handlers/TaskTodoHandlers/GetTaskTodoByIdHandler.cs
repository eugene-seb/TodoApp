using Application.DTOs.TaskTodoDtos;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Queries.TaskTodoQueries;
using AutoMapper;
using Domain.Exceptions;
using MediatR;

namespace Application.Handlers.TaskTodoHandlers;

public class GetTaskTodoByIdHandler(
    ITaskTodoRepository taskTodoRepository,
    ICacheService cacheService,
    IMapper mapper
    ) : IRequestHandler<GetTaskTodoByIdQuery, TaskTodoDto>
{
    public async Task<TaskTodoDto> Handle(GetTaskTodoByIdQuery request, CancellationToken cancellationToken)
    {
        var taskTodoDto = await cacheService.GetTaskTodoFromCache(
            taskId: request.TaskId,
            userId: request.UserId,
            cancellationToken: cancellationToken
        );

        if (taskTodoDto is not null)
            return taskTodoDto;
        else
        {
            var taskTodo = await taskTodoRepository
            .GetByIdAsync(
                userId: request.UserId,
                taskId: request.TaskId,
                cancellationToken: cancellationToken)
            ?? throw new NotFoundException($"Task not found: TaskId {request.TaskId}");

            taskTodoDto = mapper.Map<TaskTodoDto>(taskTodo);

            await cacheService.AddTaskTodoToCache(
                userId: request.UserId,
                taskId: request.TaskId,
                taskTodoDto: taskTodoDto,
                cancellationToken: cancellationToken
            );

            return taskTodoDto;
        }
    }
}
