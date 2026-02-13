using TaskFlow.Domain.Common;
using TaskFlow.Domain.Events;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// User entity - demonstrates encapsulation and domain logic.
///
/// INTERVIEW CONCEPTS:
/// 1. Private setters - data can only be modified through methods
/// 2. Domain validation - entity protects its own invariants
/// 3. Factory method (Create) - encapsulates creation logic
/// 4. No public parameterless constructor except for EF Core
/// </summary>
public class User : AuditableEntity
{
    public string Email { get; private set; } = null!;
    public string Username { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    // Navigation properties
    private readonly List<Project> _ownedProjects = new();
    public IReadOnlyCollection<Project> OwnedProjects => _ownedProjects.AsReadOnly();

    private readonly List<ProjectMember> _projectMemberships = new();
    public IReadOnlyCollection<ProjectMember> ProjectMemberships => _projectMemberships.AsReadOnly();

    private readonly List<TaskItem> _assignedTasks = new();
    public IReadOnlyCollection<TaskItem> AssignedTasks => _assignedTasks.AsReadOnly();

    // Refresh tokens for JWT auth
    private readonly List<RefreshToken> _refreshTokens = new();
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    // EF Core needs this - always make it private or protected
    private User() { }

    // Factory method - controls how users are created
    public static User Create(string email, string username, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty", nameof(username));
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(passwordHash));

        var user = new User
        {
            Email = email.ToLowerInvariant().Trim(),
            Username = username.Trim(),
            PasswordHash = passwordHash,
            IsActive = true
        };

        // Raise domain event - other parts of system can react
        user.AddDomainEvent(new UserCreatedEvent(user.Id, user.Email));

        return user;
    }

    public void UpdateProfile(string? firstName, string? lastName)
    {
        FirstName = firstName?.Trim();
        LastName = lastName?.Trim();
        SetUpdatedAt();
    }

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        SetUpdatedAt();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdatedAt();
    }

    public void AddRefreshToken(RefreshToken token)
    {
        _refreshTokens.Add(token);
    }

    public void RemoveOldRefreshTokens(int keepCount = 5)
    {
        // Keep only the most recent tokens
        var tokensToRemove = _refreshTokens
            .OrderByDescending(t => t.CreatedAt)
            .Skip(keepCount)
            .ToList();

        foreach (var token in tokensToRemove)
        {
            _refreshTokens.Remove(token);
        }
    }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
