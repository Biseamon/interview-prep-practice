using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Events;

/// <summary>
/// Domain events related to Projects.
/// </summary>

public record ProjectCreatedEvent(Guid ProjectId, string Name, Guid OwnerId) : BaseDomainEvent;

public record ProjectArchivedEvent(Guid ProjectId, string Name) : BaseDomainEvent;
