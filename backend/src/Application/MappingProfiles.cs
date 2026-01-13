using Application.DTOs.TaskTodoDtos;
using Application.DTOs.UserAccountDtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Application;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // Mapping for user
        CreateMap<UserAccount, UserAuthenticatedDto>();

        // Mapping for task
        CreateMap<TaskTodo, TaskTodoDto>();

        // TaskTodo --> UpdateTaskTodoDto
        CreateMap<TaskTodo, UpdateTaskTodoDto>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
            // UpdateTaskTodoDto --> TaskTodo
            .ReverseMap()
            .ForMember(dest => dest.Priority, opt => 
                opt.MapFrom(src => PriorityExtensions.FromString(src.Priority)));

        // TaskTodo --> CreateTaskTodoDto
        CreateMap<TaskTodo, CreateTaskTodoDto>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
            // CreateTaskTodoDto --> TaskTodo
            .ReverseMap()
            .ForMember(dest => dest.Priority, opt => 
                opt.MapFrom(src => PriorityExtensions.FromString(src.Priority)));;
    }
}
