using AuthTemplate.CrossCutting.Configurations;

namespace AuthTemplate.Api.Middlewares;

public sealed class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = ResolveCorrelationId(context);

        context.Items[RequestConstants.CorrelationItemKey] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[RequestConstants.CorrelationIdHeader] = correlationId;
            return Task.CompletedTask;
        });

        await _next(context);
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        var headerValue = context.Request.Headers[RequestConstants.CorrelationIdHeader].ToString();

        return string.IsNullOrWhiteSpace(headerValue) ? Guid.NewGuid().ToString() : headerValue;
    }
}
