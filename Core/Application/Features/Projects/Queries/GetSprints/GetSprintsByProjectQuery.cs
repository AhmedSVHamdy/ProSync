using Core.Application.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.Projects.Queries.GetSprints
{
    public class GetSprintsByProjectQuery : IRequest<List<SprintResponseDto>>
    {
        public Guid ProjectId { get; set; }
    }
}
