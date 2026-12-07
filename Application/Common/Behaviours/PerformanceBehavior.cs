using Application.Common.MultiTenancy;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Application.Common.Behaviours
{
    public class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
        private const int SlowThresholdMs = 500;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            var timer = Stopwatch.StartNew();   // محلي، مش field، عشان آمن مع الـ concurrency

            var response = await next(ct);

            timer.Stop();

            if (timer.ElapsedMilliseconds > SlowThresholdMs)
            {
                logger.LogWarning(
                    "Slow request {RequestName} took {ElapsedMs} ms | Tenant: {TenantId} | User: {UserId}",
                    typeof(TRequest).Name,
                    timer.ElapsedMilliseconds,
                    TenantProviderAccessor.TenantId,
                    TenantProviderAccessor.CurrentUserId);
            }

            return response;
        }
    }
}
