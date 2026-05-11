using Serilog.Context;

namespace TaskTracker.Api.Middleware;

/// <summary>
/// Reads X-Correlation-Id from the inbound request (or generates one), echoes it on the
/// response, and pushes it into Serilog's LogContext so every log line in the request
/// scope carries it.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext ctx)
    {
        var id = ctx.Request.Headers.TryGetValue(HeaderName, out var v) && !string.IsNullOrWhiteSpace(v)
            ? v.ToString()
            : Guid.NewGuid().ToString("N");

        ctx.Response.Headers[HeaderName] = id;
        ctx.TraceIdentifier = id;

        using (LogContext.PushProperty("CorrelationId", id))
        {
            await next(ctx);
        }
    }
}
