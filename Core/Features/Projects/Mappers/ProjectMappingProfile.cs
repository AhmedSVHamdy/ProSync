using Application.Features.Projects.Dto;
using AutoMapper;
using Domain.Projects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Projects.Mappers
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<Project, ProjectResponseDto>();
        }
    }
}
