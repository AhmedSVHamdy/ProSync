using Domain.Projects;
using Infrastructure.ApplicationDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ProSyncContext context) : base(context) { }

      
      
        public Task<(List<Project> Items, int TotalCount)> GetPagedByTenantIdAsync(
    Guid tenantId, int page, int pageSize, CancellationToken ct = default)
    => _context.Projects.AsNoTracking()
        .Where(p => p.TenantId == tenantId)
        .OrderBy(p => p.Id)
        .ToPagedAsync(page, pageSize, ct);
    }
}
