using System;
using Application.DTOs.TaskTodoDtos;
using Application.DTOs.UserAccountDtos;
using AutoMapper;
using Domain.Entities;

namespace Application;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<UserAccount, UserAccountDto>()
            .ForMember(dest => dest.TaskTodos, opt => opt.MapFrom(src => src.TaskTodos));

        CreateMap<TaskTodo, TaskTodoDto>();
    }
}
