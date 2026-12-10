using Application.Common.Model;
using Application.Features.Sprints.Dtos;
using Application.Features.Tasks.Dto;
using AutoMapper;
using Domain.Sprints;
using Domain.Tasks;
using Hangfire.Dashboard;
using MediatR;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Tasks.Queries.GetTasks
{
    public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, PaginatedList<TaskItemResponseDto>>
    {
        private readonly ITaskItemRepository _taskItemRepository;
        private readonly IMapper _mapper;

        public GetTasksByProjectQueryHandler(ITaskItemRepository taskItemRepository, IMapper mapper)
        {
            _taskItemRepository = taskItemRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedList<TaskItemResponseDto>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
        {
            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var (tasks, total) = await _taskItemRepository.GetByProjectIdWithAssigneeAsync(
                request.ProjectId, page, pageSize, cancellationToken);

            return new PaginatedList<TaskItemResponseDto>
            {
                Items = _mapper.Map<List<TaskItemResponseDto>>(tasks),
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }
    }
}
