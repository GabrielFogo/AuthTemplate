namespace AuthTemplate.Application.Common.Dtos;

public sealed record UserDto(
    Guid Id,
    string Email,
    string UserName,
    string FirstName,
    string LastName,
    bool IsActive,
    bool EmailConfirmed,
    DateTime CreatedAtUtc,
    IReadOnlyList<string> Roles);
