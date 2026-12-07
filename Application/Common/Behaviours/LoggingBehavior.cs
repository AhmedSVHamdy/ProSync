using Application.Common.MultiTenancy;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Behaviours
{
    public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            var requestName = typeof(TRequest).Name;
            var tenantId = TenantProviderAccessor.TenantId;
            var userId = TenantProviderAccessor.CurrentUserId;

            // بنسجل الاسم والمستخدم والـ Tenant بس، من غير محتوى الـ Request (فيه Passwords/OTP/Tokens)
            logger.LogInformation(
                "Handling {RequestName} | Tenant: {TenantId} | User: {UserId}",
                requestName, tenantId, userId);

            var response = await next(ct);

            logger.LogInformation("Handled {RequestName}", requestName);

            return response;
        }
    }
}
