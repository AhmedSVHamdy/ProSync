using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Users
{
    public interface IUserSettingsRepository : IGenericRepository<UserSettings>
    {
        Task<UserSettings?> GetByUserIdAsync(Guid userId);

    }
}
