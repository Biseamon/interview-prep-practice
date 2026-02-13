using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Events;

/// <summary>
/// Domain events related to Tasks.
///
/// INTERVIEW TALKING POINT:
/// These events are captured in the entity and dispatched by Infrastructure.
/// This enables:
/// - Sending notifications when task status changes
/// - Logging audit trail when tasks are modified
/// - Updating real-time UI via SignalR
/// - Triggering webhooks for integrations
/// All without the Task entity knowing about any of these concerns.
/// </summary>

public record TaskCreatedEvent(Guid TaskId, string Title, Guid ProjectId) : BaseDomainEvent;

public record TaskCompletedEvent(Guid TaskId, string Title, Guid ProjectId) : BaseDomainEvent;

public record TaskStatusChangedEvent(
    Guid TaskId,
    TaskItemStatus OldStatus,
    TaskItemStatus NewStatus) : BaseDomainEvent;

public record TaskAssignedEvent(
    Guid TaskId,
    Guid? PreviousAssigneeId,
    Guid? NewAssigneeId) : BaseDomainEvent;
