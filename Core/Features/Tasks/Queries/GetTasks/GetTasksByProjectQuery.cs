using Application.Features.Tasks.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Tasks.Queries.GetTasks
{
    public class GetTasksByProjectQuery : IRequest<List<TaskItemResponseDto>>
    {
        public Guid ProjectId { get; set; }
    }
}
