using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Users
{
    public enum UserRole
    {
        Owner = 1,      // صاحب الـ Workspace
        Admin = 2,      // مدير
        Member = 3      // موظف عادي
    }
}
