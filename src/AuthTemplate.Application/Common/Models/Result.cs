namespace AuthTemplate.Application.Common.Models;

public class Result
{
    protected Result(bool succeeded, IReadOnlyList<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors;
    }

    public bool Succeeded { get; }

    public bool Failed => !Succeeded;

    public IReadOnlyList<string> Errors { get; }

    public static Result Success() => new(true, Array.Empty<string>());

    public static Result Failure(params string[] errors) => new(false, errors);

    public static Result Failure(IEnumerable<string> errors) => new(false, errors.ToArray());
}

public sealed class Result<TValue> : Result
{
    private Result(bool succeeded, TValue? value, IReadOnlyList<string> errors)
        : base(succeeded, errors)
    {
        Value = value;
    }

    public TValue? Value { get; }

    public static Result<TValue> Success(TValue value) => new(true, value, Array.Empty<string>());

    public static new Result<TValue> Failure(params string[] errors) => new(false, default, errors);

    public static new Result<TValue> Failure(IEnumerable<string> errors) => new(false, default, errors.ToArray());
}
