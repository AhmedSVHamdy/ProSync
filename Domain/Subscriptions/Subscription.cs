using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Subscriptions
{
    public class Subscription : TenantEntity
    {
        public string PlanTier { get; set; } = string.Empty;
        public int MaxEmployees { get; set; } 
        public bool GitHubEnabled { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
