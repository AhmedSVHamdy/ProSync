using Application.Features.Projects.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Projects.Queries.GetProjects
{
    public class GetAllProjectsQuery : IRequest<List<ProjectResponseDto>>
    {
        public Guid TenantId { get; set; }
    }
}
