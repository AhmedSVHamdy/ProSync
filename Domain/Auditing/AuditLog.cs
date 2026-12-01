using Domain.Common;
using Domain.Tasks;
using Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Auditing
{
    public class AuditLog : TenantEntity
    {
        public string Action { get; set; } = string.Empty;       
        public DateTime Timestamp { get; set; }
        public Guid? UserId { get; set; }
        public User? User { get; set; } = null!;
        public Guid? TaskItemId { get; set; }    
        public TaskItem? TaskItem { get; set; } = null!;
    }
}
