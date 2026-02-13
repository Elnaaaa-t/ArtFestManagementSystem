using Serilog.Context;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        // Check if header exists
        var correlationId = context.Request.Headers[CorrelationIdHeader]
            .FirstOrDefault();

        // If not present, generate new one
        if (string.IsNullOrEmpty(correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
        }

        // Add to response header
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        // Attach to HttpContext
        context.Items["CorrelationId"] = correlationId;

        // Push to Serilog context
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
