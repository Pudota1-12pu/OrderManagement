using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Infrastructure.Persistence.Repositories;

namespace OrderManagement.Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementation.
/// Wraps the DbContext and exposes repositories.
/// A single SaveChangesAsync call persists all tracked changes atomically.
/// EF Core's DbContext IS the Unit of Work pattern — this class surfaces it explicitly
/// behind the IUnitOfWork interface so application code stays infrastructure-agnostic.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private bool _disposed;

    public ICustomerRepository Customers { get; }
    public IOrderRepository Orders { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Customers = new CustomerRepository(context);
        Orders = new OrderRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (!_disposed)
        {
            _context.Dispose();
            _disposed = true;
        }
    }
}
