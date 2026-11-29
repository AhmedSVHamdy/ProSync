using Core.Application.DTO;
using Core.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.Projects.Commands.UpdateProject
{
    public class UpdateProjectCommand : IRequest<ProjectResponseDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; }
    }
}
