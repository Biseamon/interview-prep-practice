using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Events;

/// <summary>
/// Domain events related to Users.
/// These events enable loose coupling - other services can react to user actions
/// without the User entity knowing about them.
/// </summary>

public record UserCreatedEvent(Guid UserId, string Email) : BaseDomainEvent;

public record UserDeactivatedEvent(Guid UserId) : BaseDomainEvent;
