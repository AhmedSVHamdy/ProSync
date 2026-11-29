using Core.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface ISubscriptionService
    {
        Task<SubscriptionCacheDto> GetSubscriptionAsync(Guid tenantId);
        Task InvalidateCacheAsync(Guid tenantId);
    }
}
