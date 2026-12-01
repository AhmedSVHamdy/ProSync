using Application.Features.Subscriptions.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Subscriptions.Queries.GetSubscriptions
{
    public class GetSubscriptionQuery : IRequest<SubscriptionResponseDto>
    {
        public Guid TenantId { get; set; }
    }
}
