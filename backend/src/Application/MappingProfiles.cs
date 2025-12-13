using Application.DTOs.TaskTodoDtos;
using Application.DTOs.UserAccountDtos;
using AutoMapper;
using Domain.Entities;

namespace Application;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // Mapping for user
        CreateMap<UserAccount, UserAuthenticatedDto>();

        // Mapping for task
        CreateMap<TaskTodo, TaskTodoDto>();

        CreateMap<TaskTodo, UpdateTaskTodoDto>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()));

        CreateMap<UpdateTaskTodoDto, TaskTodo>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src =>
                !string.IsNullOrWhiteSpace(src.Priority)
                    ? Domain.Enums.PriorityExtensions.FromString(src.Priority)
                    : Domain.Enums.Priority.Low));
        
        CreateMap<TaskTodo, CreateTaskTodoDto>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()));
    }
}
