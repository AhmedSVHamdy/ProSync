using Core.Application.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.Projects.Commands.CloseSprint
{
    public class CloseSprintCommand : IRequest<SprintSummaryDto>
    {
        public Guid Id { get; set; }
    }
}
