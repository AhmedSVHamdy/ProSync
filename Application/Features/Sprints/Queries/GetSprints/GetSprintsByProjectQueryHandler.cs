using Application.Common.Model;
using Application.Features.Sprints.Dtos;
using AutoMapper;
using Domain.Sprints;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Sprints.Queries.GetSprints
{
    public class GetSprintsByProjectQueryHandler : IRequestHandler<GetSprintsByProjectQuery, PaginatedList<SprintResponseDto>>
    {
        private readonly ISprintRepository _sprintRepository;
        private readonly IMapper _mapper;

        public GetSprintsByProjectQueryHandler(ISprintRepository sprintRepository, IMapper mapper)
        {
            _sprintRepository = sprintRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedList<SprintResponseDto>> Handle(
           GetSprintsByProjectQuery request, CancellationToken cancellationToken)
        {
            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var (sprints, total) = await _sprintRepository.GetPagedByProjectIdAsync(
                request.ProjectId, page, pageSize, cancellationToken);

            return new PaginatedList<SprintResponseDto>
            {
                Items = _mapper.Map<List<SprintResponseDto>>(sprints),
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }
    }
}
