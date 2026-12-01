using Application.Features.Authentication.Authentication;
using Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.ServiceContracts
{
    public interface ITokenIssuerService
    {
        Task<AuthResponseDto> IssueTokensAsync(User user);
        Task<Guid?> ValidateAndGetUserIdFromExpiredTokenAsync(string accessToken);
    }
}
