namespace RestaurantReservation.Application.Interfaces
{
    /// <summary>
    /// Unit of Work abstraction to coordinate transactions across multiple repositories.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Begin a new database transaction.
        /// </summary>
        Task BeginTransactionAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Commit the current transaction.
        /// </summary>
        Task CommitAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Roll back the current transaction.
        /// </summary>
        Task RollbackAsync(CancellationToken cancellationToken);
    }
}
