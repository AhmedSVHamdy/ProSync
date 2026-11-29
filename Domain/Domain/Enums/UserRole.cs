using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Enums
{
    public enum UserRole
    {
        Owner = 1,      // صاحب الـ Workspace
        Admin = 2,      // مدير
        Member = 3      // موظف عادي
    }
}
