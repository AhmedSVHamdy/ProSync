using Application.Features.Projects.Dto;
using AutoMapper;
using Domain.Projects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Projects.Queries.GetProjects
{
    public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, List<ProjectResponseDto>>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;   // هنا AutoMapper مناسبة، لأنها List كاملة بدون منطق إضافي

        public GetAllProjectsQueryHandler(IProjectRepository projectRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<List<ProjectResponseDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
        {
            var projects = await _projectRepository.GetAllByTenantIdAsync(request.TenantId);
            return _mapper.Map<List<ProjectResponseDto>>(projects);
        }
    }
}
