using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Application.DTOs.TaskTodoDtos;
using Application.Queries.TaskTodoQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Controller for managing TaskTodo items for the authenticated user.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TaskTodoController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Create a new task for the authenticated user.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskTodoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody][Required] CreateTaskTodoDto createTaskTodoDto,
        CancellationToken cancellationToken
        )
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var taskTodoDto = await _mediator
            .Send(
                new CreateTaskTodoQuery(
                    userId: userId,
                    createTaskTodoDto: createTaskTodoDto),
                cancellationToken: cancellationToken
            );

        return CreatedAtAction(nameof(Get), new { taskId = taskTodoDto.Id }, taskTodoDto);
    }

    /// <summary>
    /// Get all tasks for the authenticated user.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskTodoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? completed,
        [FromQuery] string? priority,
        [FromQuery] string? search,
        CancellationToken cancellationToken
        )
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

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

    /// <summary>
    /// Get a specific task by ID for the authenticated user.
    /// </summary>
    [HttpGet("{taskId:int}")]
    [ProducesResponseType(typeof(TaskTodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(
        int taskId, 
        CancellationToken cancellationToken
        )
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var taskTodo = await _mediator
            .Send(
                new GetTaskTodoByIdQuery(
                    userId: userId,
                    taskId: taskId),
                cancellationToken: cancellationToken
            );

        return Ok(taskTodo);
    }

    /// <summary>
    /// Update a specific task for the authenticated user.
    /// </summary>
    [HttpPut("{taskId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int taskId, 
        [FromBody][Required] UpdateTaskTodoDto updateTaskTodoDto, 
        CancellationToken cancellationToken
        )
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        await _mediator
            .Send(
                request: new UpdateTaskTodoQuery(
                    userId: userId,
                    taskId: taskId,
                    updateTaskTodoDto: updateTaskTodoDto
                ),
                cancellationToken: cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Delete a specific task for the authenticated user.
    /// </summary>
    [HttpDelete("{taskId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int taskId, 
        CancellationToken cancellationToken
        )
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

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
