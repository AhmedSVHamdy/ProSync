using Application.Features.Sprints.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Sprints.Commands.CloseSprint
{
    public class CloseSprintCommand : IRequest<SprintSummaryDto>
    {
        public Guid Id { get; set; }
    }
}
