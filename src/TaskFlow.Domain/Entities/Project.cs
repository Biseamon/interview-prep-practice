using TaskFlow.Domain.Common;
using TaskFlow.Domain.Events;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Project entity - container for tasks.
///
/// INTERVIEW CONCEPTS:
/// 1. Rich domain model - logic lives in the entity
/// 2. Encapsulated collections - expose as IReadOnlyCollection
/// 3. Domain events for side effects
/// 4. Invariant protection (e.g., can't add task to archived project)
/// </summary>
public class Project : AuditableEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsArchived { get; private set; }

    // Owner
    public Guid OwnerId { get; private set; }
    public User Owner { get; private set; } = null!;

    // Tasks in this project
    private readonly List<TaskItem> _tasks = new();
    public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

    // Team members
    private readonly List<ProjectMember> _members = new();
    public IReadOnlyCollection<ProjectMember> Members => _members.AsReadOnly();

    private Project() { }

    public static Project Create(string name, Guid ownerId, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty", nameof(name));

        var project = new Project
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            OwnerId = ownerId,
            IsArchived = false
        };

        project.AddDomainEvent(new ProjectCreatedEvent(project.Id, project.Name, ownerId));

        return project;
    }

    public void Update(string name, string? description)
    {
        if (IsArchived)
            throw new InvalidOperationException("Cannot update an archived project");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty", nameof(name));

        Name = name.Trim();
        Description = description?.Trim();
        SetUpdatedAt();
    }

    public void Archive()
    {
        if (IsArchived)
            return;

        IsArchived = true;
        SetUpdatedAt();

        AddDomainEvent(new ProjectArchivedEvent(Id, Name));
    }

    public void Restore()
    {
        if (!IsArchived)
            return;

        IsArchived = false;
        SetUpdatedAt();
    }

    public void AddTask(TaskItem task)
    {
        if (IsArchived)
            throw new InvalidOperationException("Cannot add tasks to an archived project");

        if (_tasks.Any(t => t.Id == task.Id))
            return;

        _tasks.Add(task);
    }

    public void AddMember(ProjectMember member)
    {
        if (_members.Any(m => m.UserId == member.UserId))
            return;

        _members.Add(member);
    }

    public void RemoveMember(Guid userId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId);
        if (member != null)
        {
            _members.Remove(member);
        }
    }

    public bool IsMember(Guid userId)
    {
        return OwnerId == userId || _members.Any(m => m.UserId == userId);
    }
}
