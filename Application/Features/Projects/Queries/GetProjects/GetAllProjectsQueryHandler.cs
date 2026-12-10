using Application.Common.Model;
using Application.Features.Projects.Dto;
using AutoMapper;
using Domain.Projects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Projects.Queries.GetProjects
{
    public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, PaginatedList<ProjectResponseDto>>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;   // هنا AutoMapper مناسبة، لأنها List كاملة بدون منطق إضافي

        public GetAllProjectsQueryHandler(IProjectRepository projectRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedList<ProjectResponseDto>> Handle(
            GetAllProjectsQuery request, CancellationToken cancellationToken)
        {
            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var (projects, total) = await _projectRepository.GetPagedByTenantIdAsync(
                request.TenantId, page, pageSize, cancellationToken);

            return new PaginatedList<ProjectResponseDto>
            {
                Items = _mapper.Map<List<ProjectResponseDto>>(projects),
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }
    }
}
