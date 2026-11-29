using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTO
{
    public class SubscriptionCacheDto
    {
        public string PlanTier { get; set; } = string.Empty;
        public int MaxEmployees { get; set; }
        public bool GitHubEnabled { get; set; }
    }
}
