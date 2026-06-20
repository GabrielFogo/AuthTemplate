namespace AuthTemplate.Domain.Events;

public sealed record UserRegisteredDomainEvent(Guid UserId, string Email) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
