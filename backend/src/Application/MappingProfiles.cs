using Application.DTOs.TaskTodoDtos;
using Application.DTOs.UserAccountDtos;
using AutoMapper;
using Domain.Entities;

namespace Application;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<UserAccount, UserAccountDto>();

        CreateMap<TaskTodo, TaskTodoDto>();

        CreateMap<TaskTodo, UpdateTaskTodoDto>().ReverseMap();
        
        CreateMap<TaskTodo, CreateTaskTodoDto>().ReverseMap();
    }
}
