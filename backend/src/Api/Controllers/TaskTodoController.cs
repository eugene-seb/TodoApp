using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Application.DTOs.TaskTodoDtos;
using Application.Queries;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskTodoController : ControllerBase
    {
        private IMediator _mediator;

        public TaskTodoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<TaskTodoDto>> Create(
            [FromBody][Required] CreateTaskTodoDto createTaskTodoDto,
            CancellationToken cancellationToken)
        {
            var userId = (User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                ?? throw new UnauthorizedException("Failed to get the authenticated user.");

            var taskTodoDto = await _mediator
                .Send(
                    new CreateTaskTodoQuery(
                        userId: userId,
                        createTaskTodoDto: createTaskTodoDto),
                    cancellationToken: cancellationToken
                );

            return CreatedAtAction(nameof(Get), new { taskId = taskTodoDto.Id }, taskTodoDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskTodoDto>>> GetAll(
            [FromQuery] bool? completed,
            [FromQuery] string? priority,
            [FromQuery] string? search,
            CancellationToken cancellationToken)
        {
            var userId = (User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                ?? throw new UnauthorizedException("Failed to get the authenticated user.");

            var result = await _mediator
                .Send(
                    new GetAllTaskTodoQuery(
                        userId: userId,
                        completed: completed,
                        priority: priority,
                        search: search),
                    cancellationToken: cancellationToken
                );

            return Ok(result);
        }

        [HttpGet("{taskId:int}")]
        public async Task<ActionResult<TaskTodoDto>> Get(
            int taskId,
            CancellationToken cancellationToken)
        {
            var userId = (User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                ?? throw new UnauthorizedException("Failed to get the authenticated user.");

            var taskTodo = await _mediator
                .Send(
                    new GetTaskTodoByIdQuery(
                        userId: userId,
                        taskId: taskId),
                    cancellationToken: cancellationToken
                );

            return Ok(taskTodo);
        }

        [HttpPut("{taskId:int}")]
        public async Task<ActionResult<Unit>> Update(
            int taskId,
            [FromBody][Required] UpdateTaskTodoDto updateTaskTodoDto,
            CancellationToken cancellationToken)
        {
            var userId = (User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                ?? throw new UnauthorizedException("Failed to get the authenticated user.");

            await _mediator
                .Send(
                    new UpdateTaskTodoQuery(
                        userId: userId,
                        taskId: taskId,
                        updateTaskTodoDto: updateTaskTodoDto),
                    cancellationToken: cancellationToken
                );

            return NoContent();
        }

        [HttpDelete("{taskId:int}")]
        public async Task<ActionResult<Unit>> Delete(
            int taskId,
            CancellationToken cancellationToken)
        {
            var userId = (User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                ?? throw new UnauthorizedException("Failed to get the authenticated user.");

            await _mediator
                .Send(
                    new DeleteTaskTodoQuery(
                        userId: userId,
                        taskId: taskId),
                    cancellationToken: cancellationToken
                );

            return NoContent();
        }
    }
}
