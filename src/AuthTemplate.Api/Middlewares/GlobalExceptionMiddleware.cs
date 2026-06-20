using System.Text.Json;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.CrossCutting.Configurations;
using AuthTemplate.Domain.Exceptions;
using ApplicationExceptions = AuthTemplate.Application.Common.Exceptions;

namespace AuthTemplate.Api.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items[RequestConstants.CorrelationItemKey] as string;

        _logger.LogError(
            exception,
            "Unhandled exception while processing request {Method} {Path} [CorrelationId: {CorrelationId}]",
            context.Request.Method,
            context.Request.Path,
            correlationId);

        ErrorResponse response = exception switch
        {
            ApplicationExceptions.ValidationException validationException =>
                new ValidationErrorResponse(validationException.Errors, correlationId),
            ApplicationExceptions.NotFoundException =>
                new ErrorResponse(StatusCodes.Status404NotFound, "Resource not found.", exception.Message, correlationId),
            ApplicationExceptions.ConflictException =>
                new ErrorResponse(StatusCodes.Status409Conflict, "Conflict.", exception.Message, correlationId),
            ApplicationExceptions.UnauthorizedException =>
                new ErrorResponse(StatusCodes.Status401Unauthorized, "Unauthorized.", exception.Message, correlationId),
            ApplicationExceptions.ForbiddenException =>
                new ErrorResponse(StatusCodes.Status403Forbidden, "Forbidden.", exception.Message, correlationId),
            ApplicationExceptions.BadRequestException =>
                new ErrorResponse(StatusCodes.Status400BadRequest, "Bad request.", exception.Message, correlationId),
            DomainException =>
                new ErrorResponse(StatusCodes.Status400BadRequest, "Bad request.", exception.Message, correlationId),
            _ => new ErrorResponse(
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                _environment.IsDevelopment() ? exception.ToString() : null,
                correlationId)
        };

        context.Response.Clear();
        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, response.GetType(), SerializerOptions));
    }
}
