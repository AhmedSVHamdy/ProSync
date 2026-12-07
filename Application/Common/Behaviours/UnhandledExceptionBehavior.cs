using Application.Common.MultiTenancy;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Behaviours
{
    public class UnhandledExceptionBehavior<TRequest, TResponse>(ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            try
            {
                return await next(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Unhandled exception in {RequestName} | Tenant: {TenantId} | User: {UserId}",
                    typeof(TRequest).Name,
                    TenantProviderAccessor.TenantId,
                    TenantProviderAccessor.CurrentUserId);

                throw;   // مش throw ex، عشان الـ Stack Trace يفضل سليم
            }
        }
    }
}
