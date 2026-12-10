using Serilog;
using Serilog.Events;
using System.Security.Claims;

namespace WebApi.Middlewares
{
    public static class RequestLoggingExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        {
            return app.UseSerilogRequestLogging(options =>
            {
                options.GetLevel = GetLevel;
                options.EnrichDiagnosticContext = Enrich;
            });
        }

        private static LogEventLevel GetLevel(HttpContext context, double elapsed, Exception? ex)
        {
            if (ex != null || context.Response.StatusCode >= 500)
                return LogEventLevel.Error;

            if (context.Request.Path.StartsWithSegments("/metrics") && context.Response.StatusCode < 400)
                return LogEventLevel.Verbose;

            return context.Response.StatusCode >= 400
                ? LogEventLevel.Warning
                : LogEventLevel.Information;
        }

        private static void Enrich(IDiagnosticContext diagnostics, HttpContext context)
        {
            var user = context.User;

            diagnostics.Set("TenantId", user.FindFirst("TenantId")?.Value);
            diagnostics.Set("UserId", user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                      ?? user.FindFirst("sub")?.Value);
        }
    }
}
