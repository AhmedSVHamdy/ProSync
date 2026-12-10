using Domain.Notifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Notifications.Dto
{
    public class NotificationResponseDto
    {
        public Guid Id { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid? TaskItemId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
