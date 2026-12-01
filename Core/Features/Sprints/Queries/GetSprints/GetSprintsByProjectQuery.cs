using Application.Features.Sprints.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Sprints.Queries.GetSprints
{
    public class GetSprintsByProjectQuery : IRequest<List<SprintResponseDto>>
    {
        public Guid ProjectId { get; set; }
    }
}
