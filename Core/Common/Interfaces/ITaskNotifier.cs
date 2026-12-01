using Application.Features.Tasks.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces
{
    public interface ITaskNotifier
    {
        Task NotifyTaskStatusChangedAsync(Guid projectId, TaskItemResponseDto task);
        Task NotifyTaskAssignedAsync(Guid projectId, TaskItemResponseDto task);
        Task NotifyTaskEscalatedAsync(Guid projectId, Guid taskId, string taskTitle);
    }
}
