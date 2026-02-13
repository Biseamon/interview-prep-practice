using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Interfaces;

/// <summary>
/// Unit of Work pattern - coordinates multiple repository operations in a single transaction.
///
/// INTERVIEW CONCEPTS:
/// 1. Unit of Work groups multiple operations into a single transaction
/// 2. All changes are committed or rolled back together (atomicity)
/// 3. CRITICAL for fintech - ensures data consistency
///
/// EXAMPLE:
/// When creating a task:
///   - Create TaskItem
///   - Update Project (add task reference)
///   - Create AuditLog entry
/// All must succeed or all must fail. UoW handles this.
///
/// WHY NOT JUST USE DbContext.SaveChanges()?
/// - You can! But UoW provides:
///   1. Abstraction from EF Core
///   2. Single place for transaction management
///   3. Domain event dispatching before/after commit
///   4. Easier testing
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Project> Projects { get; }
    IRepository<TaskItem> Tasks { get; }
    IRepository<Comment> Comments { get; }
    IRepository<RefreshToken> RefreshTokens { get; }

    /// <summary>
    /// Saves all changes made in this unit of work to the database.
    /// Returns the number of entities written to the database.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a database transaction for operations requiring explicit transaction control.
    /// Use this when you need to coordinate operations across multiple SaveChangesAsync calls.
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
