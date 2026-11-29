using Core.Application.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.Projects.Queries.GetProjects
{
    public class GetProjectByIdQuery : IRequest<ProjectResponseDto>
    {
        public Guid Id { get; set; }
    }
}
