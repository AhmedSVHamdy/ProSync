using Core.Application.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.Projects.Queries.GetProjects
{
    public class GetAllProjectsQuery : IRequest<List<ProjectResponseDto>>
    {
        public Guid TenantId { get; set; }
    }
}
