using Domain.Common;

//using Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Authentication
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(Guid userId);
        Task RevokeAllUserTokensAsync(Guid userId);
    }
}
