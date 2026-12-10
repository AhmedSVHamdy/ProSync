using Domain.Notifications;
using Domain.Sprints;
using Domain.Users;
using Infrastructure.ApplicationDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(ProSyncContext context) : base(context) { }

        public Task<(List<Notification> Items, int TotalCount)> GetUnreadByUserIdAsync(
    Guid userId, int page, int pageSize, CancellationToken ct = default)
        {
            return _dbSet
                .AsNoTracking()
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ThenBy(n => n.Id)
                .ToPagedAsync(page, pageSize, ct);
        }

        public async Task MarkAsReadAsync(Guid notificationId, Guid userId)
        {
            await _dbSet
                .Where(n => n.Id == notificationId && n.UserId == userId)
                .ExecuteUpdateAsync(n => n.SetProperty(x => x.IsRead, true));
        }
    }
}
