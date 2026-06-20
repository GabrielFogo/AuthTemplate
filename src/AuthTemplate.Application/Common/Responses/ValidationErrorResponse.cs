namespace AuthTemplate.Application.Common.Responses;

public sealed class ValidationErrorResponse : ErrorResponse
{
    public ValidationErrorResponse(
        IReadOnlyDictionary<string, string[]> errors,
        string? correlationId = null)
        : base(400, "Validation failed.", "One or more validation errors occurred.", correlationId)
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
