using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTO
{
    public class UserSettingsResponseDto
    {
        public bool EmailNotifications { get; set; }
        public bool NotificationsEnabled { get; set; }
    }
}
