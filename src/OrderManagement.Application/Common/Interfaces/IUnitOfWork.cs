namespace OrderManagement.Application.Common.Interfaces;

/// <summary>
/// Unit of Work: coordinates persistence across repositories in a single transaction.
/// Repositories are exposed here — callers never resolve repositories directly.
/// This satisfies the requirement: "Repositories must be accessed only through the Unit of Work."
/// </summary>
public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    IOrderRepository Orders { get; }

    /// <summary>Persists all pending changes as a single atomic transaction.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
