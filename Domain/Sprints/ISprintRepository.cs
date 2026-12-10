using Domain.Common;
using Domain.Projects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Sprints
{
    public interface ISprintRepository : IGenericRepository<Sprint>
    {
        Task<(List<Sprint> Items, int TotalCount)> GetPagedByProjectIdAsync(
    Guid projectId, int page, int pageSize, CancellationToken ct = default);
    }
}
