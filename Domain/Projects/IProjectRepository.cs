using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Projects
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<List<Project>> GetAllByTenantIdAsync(Guid tenantId);
    }
}
