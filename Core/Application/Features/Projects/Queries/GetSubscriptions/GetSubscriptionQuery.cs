using Core.Application.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.Projects.Queries.GetSubscriptions
{
    public class GetSubscriptionQuery : IRequest<SubscriptionResponseDto>
    {
        public Guid TenantId { get; set; }
    }
}
