using Microsoft.EntityFrameworkCore.Storage;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementation - coordinates repositories and transactions.
///
/// INTERVIEW CONCEPTS:
/// 1. Single DbContext shared across all repositories
/// 2. Transaction management for multiple operations
/// 3. Dispose pattern for resource cleanup
/// 4. Lazy initialization of repositories
///
/// WHY LAZY INITIALIZATION?
/// - Repositories are created only when first accessed
/// - Saves memory if not all repositories are used in a request
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    // Lazy-initialized repositories
    private IRepository<User>? _users;
    private IRepository<Project>? _projects;
    private IRepository<TaskItem>? _tasks;
    private IRepository<Comment>? _comments;
    private IRepository<RefreshToken>? _refreshTokens;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    // Lazy initialization using null-coalescing assignment (??=)
    public IRepository<User> Users =>
        _users ??= new Repository<User>(_context);

    public IRepository<Project> Projects =>
        _projects ??= new Repository<Project>(_context);

    public IRepository<TaskItem> Tasks =>
        _tasks ??= new Repository<TaskItem>(_context);

    public IRepository<Comment> Comments =>
        _comments ??= new Repository<Comment>(_context);

    public IRepository<RefreshToken> RefreshTokens =>
        _refreshTokens ??= new Repository<RefreshToken>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction to commit");

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            return;

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
