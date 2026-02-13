using System.Linq.Expressions;
using TaskFlow.Domain.Common;

namespace TaskFlow.Application.Common.Interfaces;

/// <summary>
/// Generic Repository interface - defines data access contract.
///
/// INTERVIEW CONCEPTS:
/// 1. Repository Pattern - abstracts data access, making code testable
/// 2. Generic constraint (where TEntity : BaseEntity) ensures type safety
/// 3. Interface in Application layer, implementation in Infrastructure
/// 4. This is Dependency Inversion Principle (D in SOLID)
///
/// WHY USE REPOSITORY?
/// - Testability: Can mock IRepository in unit tests
/// - Flexibility: Can switch from EF Core to Dapper without changing business logic
/// - Abstraction: Business logic doesn't know about databases
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    // Query methods
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);
    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);
    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    // Command methods
    void Add(TEntity entity);
    void AddRange(IEnumerable<TEntity> entities);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
}

/// <summary>
/// Repository with specification pattern support for complex queries.
/// We'll implement this pattern later when we need complex filtering.
/// </summary>
public interface IRepositoryWithSpecification<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> FirstOrDefaultAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> ListAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);
    Task<int> CountAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Specification pattern interface - for complex query building.
/// </summary>
public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    List<string> IncludeStrings { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }
}
