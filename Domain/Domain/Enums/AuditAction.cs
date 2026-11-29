using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Enums
{
    public enum AuditAction
    {
        Created = 1,
        Updated = 2,
        Deleted = 3,
        StatusChanged = 4
    }
}
