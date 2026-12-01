using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Sprints
{
    public interface ISprintRepository : IGenericRepository<Sprint>
    {
        Task<List<Sprint>> GetByProjectIdAsync(Guid projectId);
    }
}
