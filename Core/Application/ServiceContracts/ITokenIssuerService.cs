using Core.Application.DTO.Authentication;
using Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface ITokenIssuerService
    {
        Task<AuthResponseDto> IssueTokensAsync(User user);
        Task<Guid?> ValidateAndGetUserIdFromExpiredTokenAsync(string accessToken);
    }
}
