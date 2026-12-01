using Application.Common.MultiTenancy;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class TenantProviderRepository : ITenantProviderRepository
    {
        public Guid? TenantId => TenantProviderAccessor.TenantId;
    }
}
