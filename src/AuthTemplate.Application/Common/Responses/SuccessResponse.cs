namespace AuthTemplate.Application.Common.Responses;

public sealed class SuccessResponse<T>
{
    public SuccessResponse(T data, string? message = null, string? correlationId = null)
    {
        Data = data;
        Message = message;
        CorrelationId = correlationId;
    }

    public bool Success => true;

    public T Data { get; }

    public string? Message { get; }

    public string? CorrelationId { get; }

    public DateTime TimestampUtc { get; } = DateTime.UtcNow;
}
