using Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(Guid userId, Guid tenantId, NotificationType type, string title, string message, Guid? taskItemId = null);
    }
}
