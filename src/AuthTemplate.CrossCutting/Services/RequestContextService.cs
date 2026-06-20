using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.CrossCutting.Configurations;
using Microsoft.AspNetCore.Http;

namespace AuthTemplate.CrossCutting.Services;

public sealed class RequestContextService : IRequestContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public RequestContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpContext? Context => _httpContextAccessor.HttpContext;

    public string CorrelationId
    {
        get
        {
            if (Context is null)
            {
                return string.Empty;
            }

            if (Context.Items.TryGetValue(RequestConstants.CorrelationItemKey, out var item)
                && item is string itemValue
                && !string.IsNullOrWhiteSpace(itemValue))
            {
                return itemValue;
            }

            var headerValue = Context.Request.Headers[RequestConstants.CorrelationIdHeader].ToString();

            return string.IsNullOrWhiteSpace(headerValue) ? Context.TraceIdentifier : headerValue;
        }
    }

    public string? UserAgent => Context?.Request.Headers.UserAgent.ToString();

    public string? IpAddress => Context?.Connection.RemoteIpAddress?.ToString();

    public string? TraceIdentifier => Context?.TraceIdentifier;

    public IReadOnlyDictionary<string, string?> Headers =>
        Context?.Request.Headers.ToDictionary(
            header => header.Key,
            header => (string?)header.Value.ToString())
        ?? new Dictionary<string, string?>();
}
