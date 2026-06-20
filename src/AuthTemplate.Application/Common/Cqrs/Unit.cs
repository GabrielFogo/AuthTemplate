namespace AuthTemplate.Application.Common.Cqrs;

public readonly record struct Unit
{
    public static readonly Unit Value = new();
}
