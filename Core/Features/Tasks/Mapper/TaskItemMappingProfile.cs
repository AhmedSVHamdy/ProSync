using Application.Features.Tasks.Dto;
using AutoMapper;
using Domain.Tasks;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Tasks.Mapper
{
    public class TaskItemMappingProfile : Profile
    {
        public TaskItemMappingProfile()
        {
            CreateMap<TaskItem, TaskItemResponseDto>()
                .ForMember(dest => dest.AssigneeName, opt => opt.MapFrom(src => src.Assignee.Name));
        }
    }
}
