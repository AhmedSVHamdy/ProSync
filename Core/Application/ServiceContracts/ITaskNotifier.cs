using Core.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface ITaskNotifier
    {
        Task NotifyTaskStatusChangedAsync(Guid projectId, TaskItemResponseDto task);
        Task NotifyTaskAssignedAsync(Guid projectId, TaskItemResponseDto task);
        Task NotifyTaskEscalatedAsync(Guid projectId, Guid taskId, string taskTitle);
    }
}
