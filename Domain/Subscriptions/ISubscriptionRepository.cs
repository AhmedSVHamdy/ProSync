using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Subscriptions
{
    public interface ISubscriptionRepository : IGenericRepository<Subscription>
    {
        Task<Subscription?> GetByTenantIdAsync(Guid tenantId);
    }
}
