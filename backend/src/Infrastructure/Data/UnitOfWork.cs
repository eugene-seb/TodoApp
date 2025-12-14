using Microsoft.EntityFrameworkCore.Storage;
using Application.Interfaces;

namespace Infrastructure.Data
{
    /// <summary>
    /// Unit of Work implementation using EF Core transactions.
    /// Manages a single <see cref="IDbContextTransaction"/> instance for the lifetime of an operation.
    /// </summary>
    public class UnitOfWork(TodoAppDbContext context) : IUnitOfWork
    {
        private readonly TodoAppDbContext _context = context;
        private IDbContextTransaction? _transaction;

        /// <summary>
        /// Begin a new database transaction if one is not already active.
        /// </summary>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            // Skip transaction if using InMemory provider (not supported)
            var providerName = _context.Database.ProviderName;
            if (providerName != null && providerName.Contains("InMemory"))
                return;
            if (_transaction == null)
                _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Commit and dispose the current transaction.
        /// </summary>
        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Roll back and dispose the current transaction.
        /// </summary>
        public async Task RollbackAsync(CancellationToken cancellationToken)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        /// <summary>
        /// Executes the given operation using the database execution strategy (for retriable transactions).
        /// </summary>
        public async Task ExecuteWithStrategyAsync(Func<Task> operation, CancellationToken cancellationToken = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(
                state: operation,
                operation: async (ctx, op, ct) => { await op(); return true; },
                verifySucceeded: null,
                cancellationToken: cancellationToken
            );
        }
    }
}
