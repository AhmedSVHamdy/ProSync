using Application.Common.Model;
using Application.Features.Sprints.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Sprints.Queries.GetSprints
{
    public class GetSprintsByProjectQuery : IRequest<PaginatedList<SprintResponseDto>>
    {
        public Guid ProjectId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
