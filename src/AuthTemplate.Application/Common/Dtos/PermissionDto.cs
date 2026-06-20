namespace AuthTemplate.Application.Common.Dtos;

public sealed record PermissionDto(
    Guid Id,
    string Name,
    string? Description,
    string? Group,
    DateTime CreatedAtUtc);
