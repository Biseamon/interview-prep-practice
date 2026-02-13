using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Join entity for Project-User many-to-many relationship.
///
/// INTERVIEW CONCEPT: Many-to-Many in EF Core
/// - In EF Core, explicit join entity gives you control
/// - Can add extra properties (Role, JoinedAt)
/// - Better than implicit many-to-many for complex scenarios
/// </summary>
public class ProjectMember : BaseEntity
{
    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; } = null!;

    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    public ProjectRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private ProjectMember() { }

    public static ProjectMember Create(Guid projectId, Guid userId, ProjectRole role = ProjectRole.Member)
    {
        return new ProjectMember
        {
            ProjectId = projectId,
            UserId = userId,
            Role = role,
            JoinedAt = DateTime.UtcNow
        };
    }

    public void ChangeRole(ProjectRole newRole)
    {
        Role = newRole;
        SetUpdatedAt();
    }
}

public enum ProjectRole
{
    Viewer = 0,
    Member = 1,
    Admin = 2
}
