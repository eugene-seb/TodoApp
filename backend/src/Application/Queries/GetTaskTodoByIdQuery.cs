using Application.DTOs.TaskTodoDtos;
using MediatR;

namespace Application.Queries;

public class GetTaskTodoByIdQuery : IRequest<TaskTodoDto>
{
    public int Id { get; set; }

    public GetTaskTodoByIdQuery(int id) => Id = id;
}
