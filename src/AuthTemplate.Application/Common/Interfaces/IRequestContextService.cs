namespace AuthTemplate.Application.Common.Interfaces;

public interface IRequestContextService
{
    string CorrelationId { get; }

    string? UserAgent { get; }

    string? IpAddress { get; }

    string? TraceIdentifier { get; }

    IReadOnlyDictionary<string, string?> Headers { get; }
}
