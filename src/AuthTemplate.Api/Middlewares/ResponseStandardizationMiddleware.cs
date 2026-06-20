using System.Text.Json;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.CrossCutting.Configurations;

namespace AuthTemplate.Api.Middlewares;

public sealed class ResponseStandardizationMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;

    public ResponseStandardizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        var originalBody = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        try
        {
            await _next(context);
            await WriteResponseAsync(context, buffer, originalBody);
        }
        finally
        {
            context.Response.Body = originalBody;
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, MemoryStream buffer, Stream originalBody)
    {
        buffer.Seek(0, SeekOrigin.Begin);

        var isJson = context.Response.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) ?? false;
        var isSuccess = context.Response.StatusCode is >= 200 and < 300;

        if (!isJson || !isSuccess || buffer.Length == 0)
        {
            await buffer.CopyToAsync(originalBody);
            return;
        }

        using var document = await JsonDocument.ParseAsync(buffer);
        var correlationId = context.Items[RequestConstants.CorrelationItemKey] as string;

        var envelope = new SuccessResponse<JsonElement>(
            document.RootElement.Clone(),
            correlationId: correlationId);

        var payload = JsonSerializer.SerializeToUtf8Bytes(envelope, SerializerOptions);

        context.Response.ContentLength = payload.Length;
        await originalBody.WriteAsync(payload);
    }
}
