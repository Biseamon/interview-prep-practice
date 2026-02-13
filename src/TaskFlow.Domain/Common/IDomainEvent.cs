namespace TaskFlow.Domain.Common;

/// <summary>
/// Marker interface for domain events.
///
/// INTERVIEW CONCEPT: Domain Events
/// - Part of Domain-Driven Design (DDD)
/// - Enables loose coupling between components
/// - Example: When a Task is completed, raise TaskCompletedEvent
///   - NotificationService listens and sends notification
///   - AuditService listens and logs the change
///   - Neither knows about the other (Observer pattern)
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}

/// <summary>
/// Base implementation of domain events
/// </summary>
public abstract record BaseDomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
