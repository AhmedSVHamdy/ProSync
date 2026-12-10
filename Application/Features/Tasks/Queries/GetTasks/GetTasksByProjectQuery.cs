using Application.Common.Model;
using Application.Features.Tasks.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Tasks.Queries.GetTasks
{
    public class GetTasksByProjectQuery : IRequest<PaginatedList<TaskItemResponseDto>>
    {
        public Guid ProjectId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
