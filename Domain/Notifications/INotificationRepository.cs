using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Notifications
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<List<Notification>> GetUnreadByUserIdAsync(Guid userId);
        Task MarkAsReadAsync(Guid notificationId);
    }
}
