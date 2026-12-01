using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Sla.ServiceContracts
{
    public interface ISlaEscalationService
    {
        Task CheckForOverdueCriticalTasksAsync();
    }
}
