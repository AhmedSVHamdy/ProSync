using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Common
{
    public class TenantEntity :BaseEntity
    {
        public Guid TenantId { get; set; }
    }
}
