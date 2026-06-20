namespace AuthTemplate.Application.Common.Responses;

public class ErrorResponse
{
    public ErrorResponse(int status, string title, string? detail = null, string? correlationId = null)
    {
        Status = status;
        Title = title;
        Detail = detail;
        CorrelationId = correlationId;
    }

    public bool Success => false;

    public int Status { get; }

    public string Title { get; }

    public string? Detail { get; }

    public string? CorrelationId { get; }

    public DateTime TimestampUtc { get; } = DateTime.UtcNow;
}
