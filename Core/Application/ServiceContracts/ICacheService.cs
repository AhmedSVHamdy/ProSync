using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan expiration);
        Task RemoveAsync(string key);
    }
}
