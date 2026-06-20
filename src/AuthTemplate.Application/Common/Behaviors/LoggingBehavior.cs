using System.Diagnostics;
using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace AuthTemplate.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    private readonly IRequestContextService _requestContext;

    public LoggingBehavior(
        ILogger<LoggingBehavior<TRequest, TResponse>> logger,
        IRequestContextService requestContext)
    {
        _logger = logger;
        _requestContext = requestContext;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var correlationId = _requestContext.CorrelationId;

        _logger.LogInformation(
            "Handling {RequestName} [CorrelationId: {CorrelationId}]",
            requestName,
            correlationId);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await next();
            stopwatch.Stop();

            _logger.LogInformation(
                "Handled {RequestName} in {ElapsedMilliseconds}ms [CorrelationId: {CorrelationId}]",
                requestName,
                stopwatch.ElapsedMilliseconds,
                correlationId);

            return response;
        }
        catch (Exception exception)
        {
            stopwatch.Stop();

            _logger.LogError(
                exception,
                "Error handling {RequestName} after {ElapsedMilliseconds}ms [CorrelationId: {CorrelationId}]",
                requestName,
                stopwatch.ElapsedMilliseconds,
                correlationId);

            throw;
        }
    }
}
