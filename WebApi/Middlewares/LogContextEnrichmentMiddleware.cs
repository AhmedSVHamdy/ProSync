using Application.Common.MultiTenancy;
using Serilog.Context;

namespace WebApi.Middlewares
{
    public class LogContextEnrichmentMiddleware
    {
        private readonly RequestDelegate _next;

        public LogContextEnrichmentMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            // بيضيف TenantId و UserId على كل سطر Log طالع أثناء الـ Request ده
            using (LogContext.PushProperty("TenantId", TenantProviderAccessor.TenantId))
            using (LogContext.PushProperty("UserId", TenantProviderAccessor.CurrentUserId))
            {
                await _next(context);
            }
        }
    }

    public static class LogContextEnrichmentMiddlewareExtensions
    {
        public static IApplicationBuilder UseLogContextEnrichment(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LogContextEnrichmentMiddleware>();
        }
    }
}