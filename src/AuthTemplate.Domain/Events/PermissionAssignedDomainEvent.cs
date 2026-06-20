namespace AuthTemplate.Domain.Events;

public sealed record PermissionAssignedDomainEvent(Guid PermissionId, string PermissionName) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
