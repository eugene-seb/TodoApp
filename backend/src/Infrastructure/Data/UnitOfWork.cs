using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
using RestaurantReservation.Application.Interfaces;

namespace RestaurantReservation.Infrastructure.Data
{
    /// <summary>
    /// Unit of Work implementation using EF Core transactions.
    /// Manages a single <see cref="IDbContextTransaction"/> instance for the lifetime of an operation.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TodoAppDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(TodoAppDbContext context)
        {
            _context = context;
        }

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
    }
}
