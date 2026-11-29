using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface ISlaEscalationService
    {
        Task CheckForOverdueCriticalTasksAsync();
    }
}
