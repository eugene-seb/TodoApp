using Application.DTOs.TaskTodoDtos;
using Application.Queries;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskTodoController : ControllerBase
    {
        private IMediator _mediator;

        public TaskTodoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskTodoDto>>> GetAll(
            [FromQuery] bool? completed,
            [FromQuery] string? priority,
            [FromQuery] string? search,
            CancellationToken cancellationToken)
        {
            var query = new GetAllTaskTodoQuery(completed, priority, search);
            var result = await _mediator.Send(query, cancellationToken);
            
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskTodo>> Get(int id, CancellationToken cancellationToken)
        {
            var taskTodo = _mediator.Send(new GetTaskTodoByIdQuery(id), cancellationToken);

            return Ok(taskTodo);
        }
    }
}
