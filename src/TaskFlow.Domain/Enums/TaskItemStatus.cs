namespace TaskFlow.Domain.Enums;

/// <summary>
/// Status of a task item (used for Kanban board columns).
/// Note: Named TaskItemStatus to avoid conflict with System.Threading.Tasks.Task
/// </summary>
public enum TaskItemStatus
{
    Todo = 0,
    InProgress = 1,
    InReview = 2,
    Done = 3,
    Archived = 4
}
