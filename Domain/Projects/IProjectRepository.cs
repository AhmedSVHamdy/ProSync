using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Projects
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
         Task<(List<Project> Items, int TotalCount)> GetPagedByTenantIdAsync(
     Guid tenantId, int page, int pageSize, CancellationToken ct = default);
    }
}
