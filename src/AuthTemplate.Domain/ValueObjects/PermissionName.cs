using System.Text.RegularExpressions;
using AuthTemplate.Domain.Common;
using AuthTemplate.Domain.Exceptions;

namespace AuthTemplate.Domain.ValueObjects;

public sealed partial class PermissionName : ValueObject
{
    private PermissionName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static PermissionName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidPermissionNameException(value ?? string.Empty);
        }

        var normalized = value.Trim();

        if (!PermissionNameRegex().IsMatch(normalized))
        {
            throw new InvalidPermissionNameException(value);
        }

        return new PermissionName(normalized);
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9]*\.[A-Za-z][A-Za-z0-9]*$", RegexOptions.Compiled)]
    private static partial Regex PermissionNameRegex();
}
