using Domain.Common;
using Domain.Sprints;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Tasks
{
    public interface ITaskItemRepository : IGenericRepository<TaskItem>
    {
        Task<TaskItem?> GetByIdWithAssigneeAsync(Guid id);
       // Task<List<TaskItem>> GetByProjectIdWithAssigneeAsync(Guid projectId);
        Task<List<TaskItem>> GetBySprintIdAsync(Guid sprintId);   // اللي كانت Placeholder في CloseSprintCommandHandler
        Task<List<TaskItem>> GetOverdueCriticalTasksAsync(int hoursThreshold);
        Task<TaskItem?> GetByPullRequestUrlAsync(string pullRequestUrl);
        Task<(List<TaskItem> Items, int TotalCount)> GetByProjectIdWithAssigneeAsync(
   Guid projectId, int page, int pageSize, CancellationToken ct = default);
    }
}
