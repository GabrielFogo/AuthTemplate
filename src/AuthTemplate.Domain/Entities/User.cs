using AuthTemplate.Domain.Common;
using AuthTemplate.Domain.Events;
using Microsoft.AspNetCore.Identity;

namespace AuthTemplate.Domain.Entities;

public sealed class User : IdentityUser<Guid>, IAuditableEntity
{
    private readonly List<RefreshToken> _refreshTokens = new();
    private readonly List<UserPermission> _userPermissions = new();
    private readonly List<IDomainEvent> _domainEvents = new();

    public User()
    {
        Id = Guid.NewGuid();
        IsActive = true;
    }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public IReadOnlyCollection<UserPermission> UserPermissions => _userPermissions.AsReadOnly();

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public string FullName => $"{FirstName} {LastName}".Trim();

    public void ClearDomainEvents() => _domainEvents.Clear();

    public void RaiseRegisteredEvent() =>
        _domainEvents.Add(new UserRegisteredDomainEvent(Id, Email ?? string.Empty));

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
