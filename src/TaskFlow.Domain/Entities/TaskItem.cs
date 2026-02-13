using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Events;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// TaskItem entity - the core entity of our application.
/// Named TaskItem to avoid conflict with System.Threading.Tasks.Task
///
/// INTERVIEW CONCEPTS DEMONSTRATED:
/// 1. Encapsulation - private setters, modification through methods
/// 2. Domain validation - invariant protection
/// 3. Rich domain model - business logic in entity
/// 4. Domain events - raised on significant state changes
/// 5. Optimistic concurrency - RowVersion for conflict detection (fintech critical)
/// </summary>
public class TaskItem : AuditableEntity
{
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public int Position { get; private set; } // For ordering in Kanban columns

    // Optimistic concurrency - CRITICAL for fintech
    // Prevents lost updates when multiple users edit same task
    public byte[] RowVersion { get; private set; } = null!;

    // Relationships
    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; } = null!;

    public Guid? AssigneeId { get; private set; }
    public User? Assignee { get; private set; }

    public Guid ReporterId { get; private set; }
    public User Reporter { get; private set; } = null!;

    // Comments
    private readonly List<Comment> _comments = new();
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

    private TaskItem() { }

    public static TaskItem Create(
        string title,
        Guid projectId,
        Guid reporterId,
        string? description = null,
        Priority priority = Priority.Medium,
        DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty", nameof(title));

        var task = new TaskItem
        {
            Title = title.Trim(),
            Description = description?.Trim(),
            ProjectId = projectId,
            ReporterId = reporterId,
            Status = TaskItemStatus.Todo,
            Priority = priority,
            DueDate = dueDate,
            Position = 0 // Will be set when added to project
        };

        task.AddDomainEvent(new TaskCreatedEvent(task.Id, task.Title, projectId));

        return task;
    }

    public void UpdateDetails(string title, string? description, Priority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty", nameof(title));

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        SetUpdatedAt();
    }

    public void ChangeStatus(TaskItemStatus newStatus)
    {
        if (Status == newStatus)
            return;

        var oldStatus = Status;
        Status = newStatus;
        SetUpdatedAt();

        // Raise event when task is completed
        if (newStatus == TaskItemStatus.Done)
        {
            AddDomainEvent(new TaskCompletedEvent(Id, Title, ProjectId));
        }

        AddDomainEvent(new TaskStatusChangedEvent(Id, oldStatus, newStatus));
    }

    public void AssignTo(Guid? userId)
    {
        if (AssigneeId == userId)
            return;

        var previousAssignee = AssigneeId;
        AssigneeId = userId;
        SetUpdatedAt();

        AddDomainEvent(new TaskAssignedEvent(Id, previousAssignee, userId));
    }

    public void Unassign()
    {
        AssignTo(null);
    }

    public void UpdatePosition(int newPosition)
    {
        if (newPosition < 0)
            throw new ArgumentException("Position cannot be negative", nameof(newPosition));

        Position = newPosition;
        SetUpdatedAt();
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    // Business logic methods
    public bool IsOverdue => DueDate.HasValue && DueDate.Value.Date < DateTime.UtcNow.Date && Status != TaskItemStatus.Done;
    public bool IsCompleted => Status == TaskItemStatus.Done;
    public bool IsAssigned => AssigneeId.HasValue;
}
