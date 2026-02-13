using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Comment on a task.
/// </summary>
public class Comment : AuditableEntity
{
    public string Content { get; private set; } = null!;

    public Guid TaskItemId { get; private set; }
    public TaskItem TaskItem { get; private set; } = null!;

    public Guid AuthorId { get; private set; }
    public User Author { get; private set; } = null!;

    private Comment() { }

    public static Comment Create(string content, Guid taskItemId, Guid authorId)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Comment content cannot be empty", nameof(content));

        return new Comment
        {
            Content = content.Trim(),
            TaskItemId = taskItemId,
            AuthorId = authorId
        };
    }

    public void Update(string newContent)
    {
        if (string.IsNullOrWhiteSpace(newContent))
            throw new ArgumentException("Comment content cannot be empty", nameof(newContent));

        Content = newContent.Trim();
        SetUpdatedAt();
    }
}
