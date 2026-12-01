using Application.Features.Sprints.Dtos;
using AutoMapper;
using Domain.Sprints;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Sprints.Mappers
{
    public class SprintMappingProfile : Profile
    {
        public SprintMappingProfile()
        {
            CreateMap<Sprint, SprintResponseDto>();
        }
    }
}
