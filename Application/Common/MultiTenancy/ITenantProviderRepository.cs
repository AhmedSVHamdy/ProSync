using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.MultiTenancy
{
    public interface ITenantProviderRepository
    {
        Guid? TenantId { get; }
    }
}
