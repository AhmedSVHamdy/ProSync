using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserSettings.Dtos
{
    public class UserSettingsResponseDto
    {
        public bool EmailNotifications { get; set; }
        public bool NotificationsEnabled { get; set; }
    }
}
